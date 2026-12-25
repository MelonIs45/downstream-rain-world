using System.Linq;
using Downstream.Gear;
using RWCustom;
using UnityEngine;

namespace Downstream.Creatures;

/// <summary>A linewalker as it is seen: a small round body slung between six thin legs, whose knees stand higher than its back.</summary>
internal sealed class LinewalkerGraphics : GraphicsModule
{
    private const float LongLeg = 92f;
    private const int Legs = 6;
    private const int BodySprite = Legs, HeadSprite = Legs + 1, StripeSprite = Legs + 2, EyeSprite = Legs + 4, MouthSprite = Legs + 6, Total = Legs + 8;

    // Which way each leg likes to reach, for one side.
    private static readonly float[] Angles = { 58f, 12f, -38f };

    private sealed class Leg
    {
        public Vector2 Pos, LastPos, Target;
        public float Side, Angle;
        public bool Planted;

        /// <summary>0 when straight, 1 when the knee is right up. It goes up and down smoothly.</summary>
        public Vector2 Knee, LastKnee;
    }

    private readonly LinewalkerBody walker;
    private readonly Leg[] legs = new Leg[Legs];
    private float glow, lastGlow;
    private float chew, lastChew;
    private Color dark, dust;

    /// <summary>The way it is walking.</summary>
    public Vector2 Heading;
    private Vector2 facing = Vector2.right, lastFacing = Vector2.right;

    public LinewalkerGraphics(PhysicalObject owner) : base(owner, false)
    {
        walker = (LinewalkerBody)owner;
        cullRange = 300f;
        for (int i = 0; i < Legs; i++) legs[i] = new Leg { Side = i % 2 == 0 ? 1f : -1f, Angle = Angles[i / 2] };
        Reset();
    }

    public override void Reset()
    {
        base.Reset();
        foreach (Leg leg in legs)
        {
            leg.Pos = leg.LastPos = leg.Target = leg.Knee = leg.LastKnee = walker.mainBodyChunk.pos;
            leg.Planted = false;
        }
    }

    public override void Update()
    {
        base.Update();
        lastGlow = glow;
        glow = Mathf.Lerp(glow, walker.dead ? -0.6f : walker.Anger, 0.15f);
        lastChew = chew;
        if (walker.Chewing) chew += walker.AI.Angry ? 0.9f : 0.3f;
        lastFacing = facing;
        if (Heading.sqrMagnitude > 0.1f) facing = Vector2.Lerp(facing, Heading, 0.12f);
        Heading *= 0.9f;

        Vector2 body = walker.mainBodyChunk.pos;
        int stepping = legs.Count(l => !l.Planted);
        foreach (Leg leg in legs)
        {
            leg.LastPos = leg.Pos;
            Vector2 way = Custom.DegToVec(90f - leg.Angle);
            way.x *= leg.Side;
            Vector2 ideal = body + way * (LongLeg * 0.66f) + walker.mainBodyChunk.vel * 7f;

            if (!walker.Gripping || walker.room == null)
            {
                // Folded in when it is dead, and loose when it is falling.
                leg.Planted = false;
                Vector2 loose = body + new Vector2(way.x * (walker.dead ? 16f : 46f), walker.dead ? -14f - way.y * 8f : 30f + way.y * 20f);
                leg.Pos = Vector2.Lerp(leg.Pos, loose, 0.2f) + walker.mainBodyChunk.vel * 0.8f;
            }
            else
            {
                // It moves a foot when the foot is out of reach, or well behind the others. Never more than half of them at a time.
                bool must = !Custom.DistLess(leg.Target, body, LongLeg * 0.95f);
                if (leg.Planted && (must || stepping < Legs / 2 && !Custom.DistLess(leg.Target, ideal, LongLeg * 0.6f)))
                {
                    leg.Target = Grip(body, ideal);
                    leg.Planted = false;
                    stepping++;
                }
                else if (!leg.Planted && must) leg.Target = Grip(body, ideal);

                float speed = 9f + walker.mainBodyChunk.vel.magnitude * 2.5f;
                if (Custom.DistLess(leg.Pos, leg.Target, speed))
                {
                    if (!leg.Planted && walker.mainBodyChunk.vel.magnitude > 0.8f) walker.room.PlaySound(SoundID.Drop_Bug_Step, leg.Target, 0.35f, 0.7f + Random.value * 0.3f);
                    leg.Pos = leg.Target;
                    leg.Planted = true;
                }
                else leg.Pos += Custom.DirVec(leg.Pos, leg.Target) * speed;
            }
            // Nothing can be longer than the leg.
            leg.Pos = body + Vector2.ClampMagnitude(leg.Pos - body, LongLeg);

            leg.LastKnee = leg.Knee;
            leg.Knee = Vector2.Lerp(leg.Knee, Bend(body, leg.Pos, leg.Side), 0.35f);
            if (!Custom.DistLess(leg.Knee, body, LongLeg)) leg.Knee = leg.LastKnee = Bend(body, leg.Pos, leg.Side);
        }
    }

    /// <summary>Where the knee goes, with both halves of the leg the same length. Up and out.</summary>
    private static Vector2 Bend(Vector2 hip, Vector2 foot, float side)
    {
        Vector2 between = foot - hip;
        float half = LongLeg * 0.54f, reach = between.magnitude * 0.5f;
        Vector2 across = Custom.PerpendicularVector(between.normalized);
        if (Vector2.Dot(across, new Vector2(side * 0.8f, 1f)) < 0f) across = -across;
        return hip + between * 0.5f + across * Mathf.Sqrt(Mathf.Max(0f, half * half - reach * reach));
    }

    /// <summary>The best place for a foot near a spot: the edge of something solid, a pole, a rope, or failing that the wall behind.</summary>
    private Vector2 Grip(Vector2 body, Vector2 ideal)
    {
        Room room = walker.room;
        IntVector2 middle = room.GetTilePosition(ideal);
        Vector2 best = body + (ideal - body) * 0.5f;
        float nearest = float.MaxValue;
        void Try(Vector2 spot, float worse)
        {
            if (!Custom.DistLess(spot, body, LongLeg * 0.9f)) return;
            float score = Vector2.Distance(spot, ideal) + worse;
            if (score >= nearest) return;
            nearest = score;
            best = spot;
        }

        for (int x = -4; x <= 4; x++)
            for (int y = -4; y <= 4; y++)
            {
                IntVector2 at = middle + new IntVector2(x, y);
                Room.Tile tile = room.GetTile(at);
                if (tile.Solid) continue;
                Vector2 centre = room.MiddleOfTile(at);
                Vector2 inside = new(Mathf.Clamp(ideal.x, centre.x - 9f, centre.x + 9f), Mathf.Clamp(ideal.y, centre.y - 9f, centre.y + 9f));
                foreach (IntVector2 way in Custom.fourDirections)
                    if (room.GetTile(at + way).Solid) Try(way.x != 0 ? new Vector2(centre.x + way.x * 10f, inside.y) : new Vector2(inside.x, centre.y + way.y * 10f), 0f);
                if (tile.verticalBeam) Try(new Vector2(centre.x, inside.y), 0f);
                if (tile.horizontalBeam) Try(new Vector2(inside.x, centre.y), 0f);
                if (tile.wallbehind) Try(inside, 40f);
            }
        if (walker.AI.Meal?.Rope is IClimbableVine rope)
            for (int i = 0; i < rope.TotalPositions(); i++) Try(rope.Pos(i), 10f);
        return best;
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[Total];
        for (int i = 0; i < Legs; i++) sLeaser.sprites[i] = TriangleMesh.MakeLongMesh(2, false, false);
        sLeaser.sprites[BodySprite] = new FSprite("Circle20");
        sLeaser.sprites[HeadSprite] = new FSprite("Circle20");
        for (int i = 0; i < 2; i++)
        {
            sLeaser.sprites[StripeSprite + i] = new FSprite("pixel") { scaleX = 2f, scaleY = 9f - i * 2f };
            sLeaser.sprites[EyeSprite + i] = new FSprite("Circle20") { scale = 0.16f };
            sLeaser.sprites[MouthSprite + i] = new FSprite("pixel") { scaleX = 1.6f, scaleY = 9f, anchorY = 0f };
        }
        AddToContainer(sLeaser, rCam, null!);
        base.InitiateSprites(sLeaser, rCam);
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        if (culled) return;
        Vector2 body = Vector2.Lerp(walker.bodyChunks[0].lastPos, walker.bodyChunks[0].pos, timeStacker) - camPos;
        Vector2 back = Vector2.Lerp(walker.bodyChunks[1].lastPos, walker.bodyChunks[1].pos, timeStacker) - camPos;
        float shine = Mathf.Lerp(lastGlow, glow, timeStacker);
        if (walker.Consious && walker.AI.Stiff) body += Custom.RNV() * 1.5f;

        for (int i = 0; i < Legs; i++)
        {
            Leg leg = legs[i];
            Vector2 hip = Vector2.Lerp(body, back, 0.35f) + new Vector2(leg.Side * 5f, 0f);
            Vector2 knee = Vector2.Lerp(leg.LastKnee, leg.Knee, timeStacker) - camPos, foot = Vector2.Lerp(leg.LastPos, leg.Pos, timeStacker) - camPos;
            var mesh = (TriangleMesh)sLeaser.sprites[i];
            Section(mesh, 0, hip, knee, 2.1f, 1.5f);
            Section(mesh, 4, knee, foot, 1.5f, 0.6f);
        }

        Vector2 along = (body - back).normalized;
        FSprite abdomen = sLeaser.sprites[BodySprite], head = sLeaser.sprites[HeadSprite];
        Vector2 belly = Vector2.Lerp(back, body, 0.2f);
        abdomen.SetPosition(belly);
        abdomen.scaleX = 0.82f;
        abdomen.scaleY = 1.12f;
        abdomen.rotation = Custom.VecToDeg(along);
        head.SetPosition(body + along * 3f);
        head.scale = 0.62f;

        // It looks where it is going, or at whoever it is after.
        Vector2 look = Vector2.Lerp(lastFacing, facing, timeStacker);
        if (walker.Consious && walker.AI.Target is Player thief && thief.room == walker.room) look = (thief.mainBodyChunk.pos - camPos - body).normalized;
        Vector2 aside = Custom.PerpendicularVector(look);
        float bite = Mathf.Sin(Mathf.Lerp(lastChew, chew, timeStacker));
        for (int i = 0; i < 2; i++)
        {
            float side = i == 0 ? 1f : -1f;
            FSprite stripe = sLeaser.sprites[StripeSprite + i], eye = sLeaser.sprites[EyeSprite + i], mouth = sLeaser.sprites[MouthSprite + i];
            stripe.SetPosition(belly - along * (2f + i * 4f));
            stripe.rotation = Custom.VecToDeg(along) + 90f;
            eye.SetPosition(body + along * 3f + look * 3f + aside * (side * 3f));
            eye.scale = Mathf.Lerp(0.16f, 0.24f, shine);
            eye.color = Color.Lerp(Color.Lerp(dark, Linewalker.Eyes, 0.75f + shine), Color.white, shine * 0.5f);
            mouth.SetPosition(body + along * 3f + look * 4f + aside * (side * 2.5f));
            mouth.rotation = Custom.VecToDeg(look) - side * (12f + 16f * bite - 10f * shine);
        }
    }

    private static void Section(TriangleMesh mesh, int first, Vector2 from, Vector2 to, float wide, float thin)
    {
        Vector2 side = Custom.PerpendicularVector((to - from).normalized);
        mesh.MoveVertice(first, from - side * wide);
        mesh.MoveVertice(first + 1, from + side * wide);
        mesh.MoveVertice(first + 2, to - side * thin);
        mesh.MoveVertice(first + 3, to + side * thin);
    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        dark = palette.blackColor;
        dust = Color.Lerp(palette.blackColor, new Color(0.55f, 0.44f, 0.3f), Mathf.Lerp(0.4f, 0.15f, palette.darkness));
        foreach (FSprite sprite in sLeaser.sprites) sprite.color = dark;
        for (int i = 0; i < 2; i++) sLeaser.sprites[StripeSprite + i].color = dust;
    }
}
