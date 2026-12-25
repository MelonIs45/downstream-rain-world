using System;
using RWCustom;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Downstream.Creatures;

/// <summary>A linewalker's body: walking, eating, catching and throwing. Its long legs let it hold on to anything within a tile of it.</summary>
internal sealed class LinewalkerBody : InsectoidCreature
{
    private const float Stroll = 1.7f, Chase = 5.4f, Lift = 21f;

    public LinewalkerAI AI = null!;

    private int falling;
    private int reaching;
    private IntVector2 reachingFor;

    // The tile its feet are on. Its body can be a tile higher, so it only counts as having moved on once it gets to the next one.
    private IntVector2? standing;
    private int holding;
    private int sated;

    /// <summary>It is holding on to something, rather than falling.</summary>
    public bool Gripping { get; private set; }

    /// <summary>0 when calm, 1 when it is after someone.</summary>
    public float Anger { get; private set; }

    /// <summary>It is at its line, with its mouth on it.</summary>
    public bool Chewing { get; private set; }

    private new HealthState State => (HealthState)abstractCreature.state;

    public LinewalkerBody(AbstractCreature abstractCreature, World world) : base(abstractCreature, world)
    {
        bodyChunks = new[] { new BodyChunk(this, 0, default, 8f, 0.45f), new BodyChunk(this, 1, default, 7f, 0.25f) };
        bodyChunkConnections = new[] { new BodyChunkConnection(bodyChunks[0], bodyChunks[1], 11f, BodyChunkConnection.Type.Normal, 1f, 0.4f) };
        airFriction = 0.999f;
        gravity = 0.9f;
        bounce = 0.1f;
        surfaceFriction = 0.4f;
        collisionLayer = 1;
        waterFriction = 0.96f;
        buoyancy = 0.95f;
    }

    public override void InitiateGraphicsModule()
    {
        graphicsModule ??= new LinewalkerGraphics(this);
        graphicsModule.Reset();
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (room == null || enteringShortCut.HasValue) return;

        if (falling > 0) falling--;
        if (reaching > 0) reaching--;
        if (sated > 0) sated--;
        // A knock makes it cling on and shake. Only dying makes it let go.
        Gripping = !dead && falling == 0 && Submersion < 0.5f && (reaching > 0 || Foothold(mainBodyChunk.pos) != null);
        Chewing = false;
        if (dead)
        {
            Anger = 0f;
            return;
        }

        if (Gripping)
        {
            for (int i = 0; i < 2; i++) bodyChunks[i].vel *= 0.8f;
            mainBodyChunk.vel.y += gravity;
            // The back of it hangs a little.
            bodyChunks[1].vel.y += gravity * 0.75f;
        }
        GoThroughFloors = true;

        if (!Consious)
        {
            if (Gripping) mainBodyChunk.vel += Custom.RNV() * 1.5f;
            return;
        }
        if (State.health < 1f) State.health = Mathf.Min(1f, State.health + 0.0004f);
        AI.Update();
        Anger = Mathf.MoveTowards(Anger, AI.Angry ? 1f : AI.Stiff ? 0.6f : 0f, 0.05f);
        if (grasps[0]?.grabbed is Player caught) Carry(caught, eu);
        else if (Gripping) Act();
        else if (Submersion > 0.3f) mainBodyChunk.vel.y += 0.6f;
    }

    private void Act()
    {
        // Stiff, and shaking the line.
        if (AI.Stiff)
        {
            mainBodyChunk.vel *= 0.5f;
            mainBodyChunk.vel += Custom.RNV() * 1.2f;
            Cling();
            return;
        }
        if (AI.Angry && AI.Target is Player thief && thief.room == room && sated == 0)
        {
            float gap = Vector2.Distance(mainBodyChunk.pos, thief.mainBodyChunk.pos);
            if (gap < Dinner.Reach && Catch(thief)) return;
            // Close enough to go straight at him.
            if (gap < 90f && AI.Meal?.Rope == null && room.VisualContact(mainBodyChunk.pos, thief.mainBodyChunk.pos))
            {
                Head(thief.mainBodyChunk.pos, Chase);
                reaching = Math.Max(reaching, 2);
                return;
            }
        }
        if (AI.AtMeal)
        {
            Vector2 seat = room.MiddleOfTile(AI.Meal!.Seat);
            mainBodyChunk.vel += Vector2.ClampMagnitude((seat - mainBodyChunk.pos) * 0.06f, 1f);
            Chewing = true;
            return;
        }
        Walk(AI.Angry ? Chase : AI.Hurrying ? Chase * 0.6f : Stroll);
    }

    private void Walk(float speed)
    {
        if (reaching > 0)
        {
            Head(Above(reachingFor), speed);
            if (!Reached(reachingFor)) return;
            reaching = 0;
            standing = reachingFor;
            return;
        }

        // Knocked away from there, or somewhere new.
        if (standing is not IntVector2 was || !Custom.DistLess(mainBodyChunk.pos, Above(was), 40f)) standing = Foothold(mainBodyChunk.pos);
        if (standing is not IntVector2 at) return;
        var pather = (StandardPather)AI.pathFinder;
        MovementConnection step = pather.FollowPath(room.GetWorldCoordinate(at), true);
        if (step == default) return;
        MovementConnection.MovementType type = step.type;
        if (type == MovementConnection.MovementType.ShortCut || type == MovementConnection.MovementType.NPCTransportation)
        {
            // It never leaves its room, and only goes in for the rain. While a new route is being worked out the old one can still lead home, so it waits.
            ShortcutData.Type into = room.shortcutData(step.StartTile).shortCutType;
            if (shortcutDelay > 0 || into != ShortcutData.Type.Normal && !(into == ShortcutData.Type.CreatureHole && AI.GoingHome)) return;
            enteringShortCut = step.StartTile;
            if (type == MovementConnection.MovementType.NPCTransportation) NPCTransportationDestination = step.destinationCoord;
            return;
        }
        if (type == MovementConnection.MovementType.DropToFloor || type == MovementConnection.MovementType.DropToClimb || type == MovementConnection.MovementType.DropToWater)
        {
            // Steps clear of what it is on, and lets go.
            mainBodyChunk.vel.x += Mathf.Clamp((room.MiddleOfTile(step.DestTile).x - mainBodyChunk.pos.x) * 0.2f, -3f, 3f);
            falling = 10;
            standing = null;
            return;
        }
        if (type != MovementConnection.MovementType.Standard && type != MovementConnection.MovementType.Slope && type != MovementConnection.MovementType.CeilingSlope)
        {
            reachingFor = step.DestTile;
            reaching = 40;
            return;
        }

        // Looking one step further rounds off the corners.
        Vector2 next = Above(step.DestTile);
        MovementConnection after = pather.FollowPath(step.destinationCoord, false);
        if (after != default && after.type == MovementConnection.MovementType.Standard && after.DestTile != step.StartTile) next = Vector2.Lerp(next, Above(after.DestTile), 0.5f);
        Head(next, speed);
        if (Reached(step.DestTile)) standing = step.DestTile;
    }

    /// <summary>Where its body goes when its feet are on a tile. Up on its legs, where there is room to be.</summary>
    private Vector2 Above(IntVector2 tile)
    {
        Vector2 middle = room.MiddleOfTile(tile);
        bool floor = room.GetTile(tile.x, tile.y - 1).Solid && !room.GetTile(tile.x, tile.y + 1).Solid && !room.GetTile(tile.x, tile.y + 2).Solid;
        return floor ? middle + new Vector2(0f, Lift) : middle;
    }

    private bool Reached(IntVector2 tile) => Custom.DistLess(mainBodyChunk.pos, Above(tile), 18f);

    // Half of it is lost every few steps, so this settles at the speed asked for.
    private void Head(Vector2 there, float speed)
    {
        Vector2 way = there - mainBodyChunk.pos;
        mainBodyChunk.vel += Vector2.ClampMagnitude(way * 0.1f, 1f) * (speed * 0.25f);
        if (graphicsModule is LinewalkerGraphics legs) legs.Heading = way.normalized;
    }

    /// <summary>The closest tile it can stand on, hang from or cling to, up to a tile away.</summary>
    public IntVector2? Foothold(Vector2 pos)
    {
        IntVector2 tile = room.GetTilePosition(pos);
        if (room.aimap.TileAccessibleToCreature(tile, Template)) return tile;
        IntVector2? best = null;
        float nearest = float.MaxValue;
        foreach (IntVector2 way in Custom.eightDirections)
        {
            IntVector2 beside = tile + way;
            float away = Vector2.Distance(pos, room.MiddleOfTile(beside));
            if (away >= nearest || !room.aimap.TileAccessibleToCreature(beside, Template)) continue;
            nearest = away;
            best = beside;
        }
        return best;
    }

    private bool Catch(Player thief)
    {
        if (thief.inShortcut || thief.enteringShortCut.HasValue || !Grab(thief, 0, 0, Grasp.Shareability.CanNotShare, 0.6f, true, true)) return false;
        // The game only gives him his chance to stab free of creatures it knows.
        thief.dangerGrasp = grasps[0];
        thief.dangerGraspTime = 0;
        holding = Dinner.Hold;
        room.PlaySound(SoundID.Drop_Bug_Grab_Creature, mainBodyChunk, false, 1f, 0.8f);
        return true;
    }

    /// <summary>Stays by whatever it is holding on to, however much it shakes.</summary>
    private void Cling()
    {
        if (Gripping && Foothold(mainBodyChunk.pos) is IntVector2 hold) mainBodyChunk.vel += Vector2.ClampMagnitude((room.MiddleOfTile(hold) - mainBodyChunk.pos) * 0.1f, 1.5f);
    }

    private void Carry(Player caught, bool eu)
    {
        BodyChunk held = grasps[0].grabbedChunk;
        mainBodyChunk.vel += Custom.RNV() * 2f;
        Cling();
        held.vel = mainBodyChunk.vel;
        held.MoveFromOutsideMyUpdate(eu, Vector2.Lerp(held.pos, mainBodyChunk.pos + new Vector2(0f, -16f), 0.4f));
        if (--holding > 0) return;

        // Off to whichever side is emptier.
        int side = Space(1) == Space(-1) ? (Random.value < 0.5f ? 1 : -1) : Space(1) > Space(-1) ? 1 : -1;
        LoseAllGrasps();
        caught.SetKillTag(abstractCreature);
        foreach (BodyChunk chunk in caught.bodyChunks) chunk.vel = new Vector2(side * Dinner.Throw, 4f);
        caught.Stun(Dinner.Dazed);
        sated = 60;
        AI.Calm();
        room.PlaySound(SoundID.Big_Spider_Jump, mainBodyChunk, false, 0.9f, 0.7f);
        mainBodyChunk.vel.x -= side * 5f;
    }

    /// <summary>How many tiles are open on one side of it.</summary>
    private int Space(int side)
    {
        IntVector2 at = room.GetTilePosition(mainBodyChunk.pos);
        int open = 0;
        while (open < 12 && !room.GetTile(at.x + side * (open + 1), at.y).Solid) open++;
        return open;
    }

    public override void Violence(BodyChunk source, Vector2? directionAndMomentum, BodyChunk hitChunk, Appendage.Pos hitAppendage, DamageType type, float damage, float stunBonus)
    {
        base.Violence(source, directionAndMomentum, hitChunk, hitAppendage, type, damage, stunBonus);
        if (dead || room == null) return;
        room.PlaySound(SoundID.Drop_Bug_Voice, mainBodyChunk, false, 0.8f, 0.6f);
        if (source?.owner is Weapon { thrownBy: Player thrower }) AI.Provoke(thrower);
    }

    public override void Stun(int st)
    {
        base.Stun(st);
        if (st > 6) LoseAllGrasps();
    }

    public override void SpitOutOfShortCut(IntVector2 pos, Room newRoom, bool spitOutAllSticks)
    {
        base.SpitOutOfShortCut(pos, newRoom, spitOutAllSticks);
        standing = null;
        Vector2 way = newRoom.ShorcutEntranceHoleDirection(pos).ToVector2();
        for (int i = 0; i < 2; i++)
        {
            bodyChunks[i].HardSetPosition(newRoom.MiddleOfTile(pos) + way * (12f - i * 11f));
            bodyChunks[i].vel = way * 2f;
        }
        graphicsModule?.Reset();
    }
}
