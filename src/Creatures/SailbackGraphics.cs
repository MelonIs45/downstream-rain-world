using RWCustom;
using UnityEngine;

namespace Downstream.Creatures;

/// <summary>
/// A sailback as it is seen: a slim body under two wide sheets of skin, with a pair of long tails.
/// It really turns as it circles, so every point on it is worked out in three directions and then flattened, looking a little down on its back.
/// </summary>
internal sealed class SailbackGraphics : GraphicsModule
{
    private const int Spans = 7, Ribs = 3, TailLinks = 9;
    private const int FarWing = 0, FarRibs = 1, Tails = FarRibs + Ribs, Body = Tails + 2, Head = Body + 1, Eyes = Head + 1, NearWing = Eyes + 2, NearRibs = NearWing + 1, Total = NearRibs + Ribs;

    // How far up something looks for each step it is away from the viewer.
    private const float LookDown = 0.42f;
    private const float Span = 74f;

    private static readonly Color Rim = new(0.62f, 0.36f, 0.24f);
    private static readonly Color Hide = new(0.40f, 0.27f, 0.20f);

    private readonly SailbackBody sailback;
    private readonly Vector2[,] tail = new Vector2[2, TailLinks], lastTail = new Vector2[2, TailLinks];
    private readonly float size, warmth;
    private float beat, lastBeat, stroke, lastStroke, heading, lastHeading, bank, lastBank, pitch, lastPitch, limp, lastLimp, shake;

    public SailbackGraphics(PhysicalObject owner) : base(owner, false)
    {
        sailback = (SailbackBody)owner;
        cullRange = 200f;
        var random = new System.Random(sailback.abstractCreature.ID.RandomSeed);
        size = 0.92f + 0.2f * (float)random.NextDouble();
        warmth = (float)random.NextDouble();
        Reset();
    }

    public override void Reset()
    {
        base.Reset();
        for (int side = 0; side < 2; side++)
            for (int i = 0; i < TailLinks; i++) tail[side, i] = lastTail[side, i] = sailback.mainBodyChunk.pos;
        heading = lastHeading = sailback.Heading;
    }

    public override void Update()
    {
        base.Update();
        (lastBeat, lastStroke, lastHeading, lastBank, lastPitch, lastLimp) = (beat, stroke, heading, bank, pitch, limp);
        beat += Mathf.Lerp(0.045f, 0.34f, sailback.Effort);
        stroke = Mathf.Lerp(stroke, Mathf.Lerp(0.12f, 1f, sailback.Effort), 0.1f);
        // Carried on past a full turn, so that it is never drawn spinning back.
        heading += Mathf.DeltaAngle(heading * Mathf.Rad2Deg, sailback.Heading * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        bank = sailback.Bank;
        if (lastBank > 5f && bank < 1f) lastBank -= Mathf.PI * 2f;
        pitch = sailback.Pitch;
        limp = Mathf.Lerp(limp, sailback.Flying ? 0f : 1f, 0.12f);
        shake = sailback.Shuddering ? Random.Range(-1f, 1f) : 0f;

        Vector2 from = sailback.mainBodyChunk.pos;
        for (int side = 0; side < 2; side++)
        {
            Vector2 root = from + Flat(-31f, side == 0 ? 2.4f : -2.4f, 0f, heading, bank, pitch);
            Vector2 back = Flat(-1f, side == 0 ? 0.25f : -0.25f, 0f, heading, bank, pitch);
            for (int i = 0; i < TailLinks; i++)
            {
                lastTail[side, i] = tail[side, i];
                Vector2 before = i == 0 ? root : tail[side, i - 1];
                // They trail behind, and sink a little.
                Vector2 rest = before + back * 8f + new Vector2(0f, -1.2f);
                tail[side, i] = Vector2.Lerp(tail[side, i], rest, 0.3f - 0.018f * i);
                if (!Custom.DistLess(tail[side, i], before, 9f)) tail[side, i] = before + Custom.DirVec(before, tail[side, i]) * 9f;
            }
        }
    }

    /// <summary>From a place on its body to one on the screen, measured from the middle of it.</summary>
    /// <param name="ahead">Towards its head.</param>
    /// <param name="side">Towards its left wing.</param>
    private Vector2 Flat(float ahead, float side, float up, float heading, float bank, float pitch)
    {
        (side, up) = (side * Mathf.Cos(bank) - up * Mathf.Sin(bank), up * Mathf.Cos(bank) + side * Mathf.Sin(bank));
        (ahead, up) = (ahead * Mathf.Cos(pitch) - up * Mathf.Sin(pitch), up * Mathf.Cos(pitch) + ahead * Mathf.Sin(pitch));
        float x = ahead * Mathf.Cos(heading) - side * Mathf.Sin(heading);
        float away = ahead * Mathf.Sin(heading) + side * Mathf.Cos(heading);
        return new Vector2(x, up + away * LookDown) * size;
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[Total];
        foreach (int wing in new[] { FarWing, NearWing })
        {
            // The front edge, the middle and the back edge at each step out along the wing.
            var triangles = new TriangleMesh.Triangle[(Spans - 1) * 4];
            for (int i = 0, t = 0; i < Spans - 1; i++)
                for (int j = 0; j < 2; j++)
                {
                    int v = i * 3 + j;
                    triangles[t++] = new TriangleMesh.Triangle(v, v + 1, v + 3);
                    triangles[t++] = new TriangleMesh.Triangle(v + 1, v + 3, v + 4);
                }
            sLeaser.sprites[wing] = new TriangleMesh("Futile_White", triangles, true);
        }
        for (int i = 0; i < Ribs; i++)
        {
            sLeaser.sprites[FarRibs + i] = TriangleMesh.MakeLongMesh(Spans - 1, true, false);
            sLeaser.sprites[NearRibs + i] = TriangleMesh.MakeLongMesh(Spans - 1, true, false);
        }
        for (int i = 0; i < 2; i++)
        {
            sLeaser.sprites[Tails + i] = TriangleMesh.MakeLongMesh(TailLinks, true, false);
            sLeaser.sprites[Eyes + i] = new FSprite("Circle20") { scale = 0.16f };
        }
        sLeaser.sprites[Body] = TriangleMesh.MakeLongMesh(6, false, false);
        sLeaser.sprites[Head] = new FSprite("Circle20");
        AddToContainer(sLeaser, rCam, null!);
        base.InitiateSprites(sLeaser, rCam);
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        if (culled) return;
        Vector2 at = Vector2.Lerp(sailback.mainBodyChunk.lastPos, sailback.mainBodyChunk.pos, timeStacker) - camPos + new Vector2(shake * 1.5f, 0f);
        float way = Mathf.Lerp(lastHeading, heading, timeStacker), tip = Mathf.Lerp(lastBank, bank, timeStacker) + shake * 0.12f, nose = Mathf.Lerp(lastPitch, pitch, timeStacker);
        float folded = Mathf.Lerp(lastLimp, limp, timeStacker), swing = Mathf.Sin(Mathf.Lerp(lastBeat, beat, timeStacker)) * Mathf.Lerp(lastStroke, stroke, timeStacker);

        // Which wing is further away changes as it turns. They cross where neither is, so the change can't be seen.
        float far = Mathf.Cos(way) * Mathf.Cos(tip) >= 0f ? 1f : -1f;
        DrawWing(sLeaser, FarWing, FarRibs, far);
        DrawWing(sLeaser, NearWing, NearRibs, -far);

        var body = (TriangleMesh)sLeaser.sprites[Body];
        Vector2 previous = At(27f, 0f, 2f);
        for (int i = 0; i < 6; i++)
        {
            Vector2 next = At(27f - (i + 1) * 10f, 0f, 2f);
            Vector2 line = next - previous, side = line.sqrMagnitude < 0.2f ? Vector2.right : Custom.PerpendicularVector(line.normalized);
            body.MoveVertice(i * 4, previous - side * Thick(i));
            body.MoveVertice(i * 4 + 1, previous + side * Thick(i));
            body.MoveVertice(i * 4 + 2, next - side * Thick(i + 1));
            body.MoveVertice(i * 4 + 3, next + side * Thick(i + 1));
            previous = next;
        }

        FSprite head = sLeaser.sprites[Head];
        head.SetPosition(At(29f, 0f, 2f));
        head.scale = 0.42f * size;
        for (int i = 0; i < 2; i++)
        {
            FSprite eye = sLeaser.sprites[Eyes + i];
            eye.SetPosition(At(32f, i == 0 ? 4f : -4f, 3f));
            // The one on the other side of its head is hidden, and both are from behind.
            eye.isVisible = (i == 0 ? 4f : -4f) * Mathf.Cos(way) + 32f * Mathf.Sin(way) * 0.3f < 3f;

            var mesh = (TriangleMesh)sLeaser.sprites[Tails + i];
            Vector2 last = At(-31f, i == 0 ? 2.4f : -2.4f, 0f);
            for (int j = 0; j < TailLinks; j++)
            {
                Vector2 to = Vector2.Lerp(lastTail[i, j], tail[i, j], timeStacker) - camPos;
                Vector2 side = Custom.PerpendicularVector((to - last).normalized) * Mathf.Lerp(1.8f, 0.6f, j / (float)TailLinks);
                mesh.MoveVertice(j * 4, last - side);
                mesh.MoveVertice(j * 4 + 1, last + side);
                if (j < TailLinks - 1)
                {
                    mesh.MoveVertice(j * 4 + 2, to - side);
                    mesh.MoveVertice(j * 4 + 3, to + side);
                }
                else mesh.MoveVertice(j * 4 + 2, to);
                last = to;
            }
        }

        Vector2 At(float ahead, float side, float up) => at + Flat(ahead, side, up, way, tip, nose);
        float Thick(int i) => size * (i switch { 0 => 3f, 1 => 4.5f, 2 => 5f, 3 => 4.5f, 4 => 3.5f, 5 => 2.5f, _ => 1.2f });

        // Out along the wing from 0 to 1, and back across it from 0 to 1.
        Vector2 Skin(float along, float across, float side)
        {
            float front = Mathf.Lerp(27f, -19f, Mathf.Pow(along, 1.4f)), back = Mathf.Lerp(-33f, -25f, along) + 7f * Mathf.Sin(along * Mathf.PI);
            float reach = Span * Mathf.Lerp(1f, 0.45f, folded) * along;
            float up = 7f * Mathf.Sin(along * Mathf.PI * 0.6f) + swing * 34f * along * along - folded * 30f * along * along - 3f * Mathf.Sin(across * Mathf.PI) * along;
            return At(Mathf.Lerp(front, back, across), side * (2f + reach), up);
        }

        void DrawWing(RoomCamera.SpriteLeaser leaser, int wing, int ribs, float side)
        {
            var skin = (TriangleMesh)leaser.sprites[wing];
            for (int i = 0; i < Spans; i++)
                for (int j = 0; j < 3; j++) skin.MoveVertice(i * 3 + j, Skin(i / (Spans - 1f), j / 2f, side));
            for (int r = 0; r < Ribs; r++)
            {
                var rib = (TriangleMesh)leaser.sprites[ribs + r];
                // Fanning out from the shoulder: along the front edge, then two across the skin.
                float end = r == 0 ? 0f : r == 1 ? 0.55f : 1f, reach = r == 2 ? 0.55f : 1f;
                Vector2 last = Skin(0f, 0.1f, side);
                for (int i = 1; i < Spans; i++)
                {
                    float along = i / (Spans - 1f);
                    Vector2 to = Skin(along * reach, Mathf.Lerp(0.1f, end, along), side), wide = Custom.PerpendicularVector((to - last).normalized) * (r == 0 ? 1.5f : 0.9f) * (1.2f - along * 0.7f);
                    int v = (i - 1) * 4;
                    rib.MoveVertice(v, last - wide);
                    rib.MoveVertice(v + 1, last + wide);
                    if (i < Spans - 1)
                    {
                        rib.MoveVertice(v + 2, to - wide);
                        rib.MoveVertice(v + 3, to + wide);
                    }
                    else rib.MoveVertice(v + 2, to);
                    last = to;
                }
            }
        }
    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        float strength = Mathf.Lerp(0.9f, 0.4f, palette.darkness);
        Color skin = Shade(Color.Lerp(Sailback.Skin, new Color(0.86f, 0.70f, 0.58f), warmth)), rim = Shade(Rim), hide = Shade(Hide);
        foreach (int wing in new[] { FarWing, NearWing })
        {
            var mesh = (TriangleMesh)sLeaser.sprites[wing];
            float shadow = wing == FarWing ? 0.22f : 0f;
            for (int i = 0; i < Spans; i++)
                for (int j = 0; j < 3; j++)
                {
                    // Thin and pale in the middle, and darker towards the tips and the back edge, so it shows against any sky.
                    float edge = Mathf.Clamp01(Mathf.Pow(i / (Spans - 1f), 2.5f) * 0.8f + (j == 2 ? 0.45f : 0f));
                    mesh.verticeColors[i * 3 + j] = Color.Lerp(Color.Lerp(skin, rim, edge), hide, shadow);
                }
            for (int r = 0; r < Ribs; r++) sLeaser.sprites[wing + 1 + r].color = Color.Lerp(rim, hide, 0.4f + shadow);
        }
        sLeaser.sprites[Body].color = Color.Lerp(hide, rim, 0.35f);
        sLeaser.sprites[Head].color = hide;
        for (int i = 0; i < 2; i++)
        {
            sLeaser.sprites[Tails + i].color = Color.Lerp(hide, rim, 0.4f);
            sLeaser.sprites[Eyes + i].color = Shade(new Color(1f, 0.93f, 0.75f));
        }

        Color Shade(Color color) => Color.Lerp(palette.blackColor, color, strength);
    }

    // Behind slugcats, so that a rider is seen on its back.
    public override void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
    {
        sLeaser.RemoveAllSpritesFromContainer();
        newContatiner ??= rCam.ReturnFContainer("Background");
        foreach (FSprite sprite in sLeaser.sprites) newContatiner.AddChild(sprite);
    }
}
