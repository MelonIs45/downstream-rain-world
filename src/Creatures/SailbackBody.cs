using System;
using System.Collections.Generic;
using System.Linq;
using Downstream.Gear;
using RWCustom;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Downstream.Creatures;

/// <summary>
/// A sailback in the air. Its back is held the way the game's vines are: press up to get on, and jump to get off.
/// It turns for a rider who leans, tires of him, shudders, and then rolls over.
/// </summary>
internal sealed class SailbackBody : Creature, IClimbableVine
{
    private enum Leg { Cross, Rise, Pass, Home }

    // How far its back reaches to each side, and how high it is.
    private const float Back = 26f, Height = 9f;

    private readonly HashSet<Player> riders = new();
    private Airways? airways;
    private Room? surveyed;

    private Leg leg = Leg.Cross;
    private Airways.Column column;
    private int lastColumn = -1;
    private IntVector2 goal;
    private float[,]? way;
    private float leaveAt;
    private float round;
    private int stuck, leaning, leaned, grudge, scared;
    private Vector2 stuckAt;

    /// <summary>Which way it is pointing, seen from above, in radians: 0 is right, and a quarter turn is away from the viewer.</summary>
    public float Heading { get; private set; }

    /// <summary>How far it is tipped to the side, in radians.</summary>
    public float Bank { get; private set; }

    /// <summary>Nose up or down, in radians.</summary>
    public float Pitch { get; private set; }

    /// <summary>From 0, gliding, to 1, flapping hard.</summary>
    public float Effort { get; private set; }

    public int Tired { get; private set; }
    public int Rolling { get; private set; }
    public bool Flying { get; private set; }
    public bool Shuddering => riders.Count > 0 && Tired > Soaring.Patience;

    public SailbackBody(AbstractCreature abstractCreature, World world) : base(abstractCreature, world)
    {
        bodyChunks = new[]
        {
            new BodyChunk(this, 0, default, 9f, 0.5f),
            new BodyChunk(this, 1, default, 7f, 0.25f),
            new BodyChunk(this, 2, default, 7f, 0.25f),
        };
        bodyChunkConnections = new[]
        {
            new BodyChunkConnection(bodyChunks[0], bodyChunks[1], 18f, BodyChunkConnection.Type.Normal, 1f, -1f),
            new BodyChunkConnection(bodyChunks[0], bodyChunks[2], 18f, BodyChunkConnection.Type.Normal, 1f, -1f),
        };
        airFriction = 0.995f;
        gravity = 0.9f;
        bounce = 0.2f;
        surfaceFriction = 0.4f;
        collisionLayer = 1;
        waterFriction = 0.92f;
        buoyancy = 1.1f;
        GoThroughFloors = true;
    }

    public override void InitiateGraphicsModule() => graphicsModule ??= new SailbackGraphics(this);

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (room == null || enteringShortCut.HasValue || inShortcut) return;
        Offer();
        if (surveyed != room)
        {
            airways = Survey(room);
            surveyed = room;
            Next();
        }

        if (grudge > 0) grudge--;
        if (scared > 0) scared--;
        Flying = Consious && Submersion < 0.5f && grabbedBy.Count == 0;
        gravity = Flying ? 0f : 0.9f;
        // It never shoves anyone, or landing on it would be impossible. Spears and rocks still find it.
        CollideWithObjects = dead;
        GoThroughFloors = Flying;

        Carry();
        if (Flying) Fly();
        else
        {
            Bank = Mathf.Lerp(Bank, 0f, 0.1f);
            Effort = Mathf.Lerp(Effort, 0f, 0.1f);
            Rolling = 0;
            way = null;
        }
        Straighten();
    }

    private void Fly()
    {
        if (abstractCreature.WantToStayInDenUntilEndOfCycle() && leg != Leg.Home) GoHome();
        else if (way == null && leg != Leg.Rise) Next();

        Vector2 at = mainBodyChunk.pos;
        IntVector2 tile = room.GetTilePosition(at);
        Vector2 want;
        if (leg == Leg.Rise) want = Rise(at);
        else
        {
            Vector2 to = room.MiddleOfTile(goal);
            if (leg == Leg.Home ? Enter(to) : Custom.DistLess(at, to, leg == Leg.Pass ? 26f : 34f) || leg == Leg.Cross && InColumn(at))
            {
                if (leg == Leg.Home) return;
                if (leg == Leg.Cross) StartRising();
                else Next();
                return;
            }
            want = Along(at, tile, to);
        }

        float level = riders.Count > 0 ? Soaring.FlapLaden : leg == Leg.Home ? 3.2f : Soaring.Flap;
        if (leg != Leg.Rise)
        {
            Effort = Mathf.Lerp(Effort, Mathf.InverseLerp(0.3f, 1.5f, want.y) + (scared > 0 ? 0.6f : 0f), 0.08f);
            want.y = Mathf.Min(want.y, level);
            if (riders.Count > 0) want.y -= 0.5f;
            // Close to the ground the air under its wings holds it up, so it skims along instead of dragging him over the floor.
            if (riders.Count > 0 && leg != Leg.Home && OverGround(at)) want.y = Mathf.Max(want.y, 0.8f);
        }
        if (Rolling > 0) want.y -= 2f;

        foreach (BodyChunk chunk in bodyChunks) chunk.vel = Vector2.Lerp(chunk.vel, want, leg == Leg.Rise ? 0.12f : 0.07f);
        Turn();
        NoticeStuck(at);
    }

    private bool OverGround(Vector2 at)
    {
        for (int i = 1; i <= 2; i++)
            if (room.GetTile(at - new Vector2(0f, 20f * i)).Terrain is Room.Tile.TerrainType.Solid or Room.Tile.TerrainType.Floor or Room.Tile.TerrainType.Slope) return true;
        return false;
    }

    /// <summary>Round and round, and up.</summary>
    private Vector2 Rise(Vector2 at)
    {
        float middle = (column.Left + column.Right + 1) * 10f, radius = Radius;
        bool laden = riders.Count > 0;
        float speed = scared > 0 ? Soaring.Scared : Soaring.Cruise;
        round += speed / radius;
        Effort = Mathf.Lerp(Effort, 0f, 0.05f);

        float across = goal.x * 20f + 10f - at.x;
        bool high = at.y >= leaveAt || at.y > (column.Top - 5) * 20f;
        // It comes out of the turn when it is pointing the right way.
        if (high && (Mathf.Abs(across) < 60f || across * -Mathf.Sin(round) > 0f && Mathf.Abs(Mathf.Sin(round)) > 0.7f)) Head(Leg.Pass, goal);

        float x = middle + Mathf.Cos(round) * radius;
        return new Vector2(-Mathf.Sin(round) * speed + (x - at.x) * 0.08f, high ? 0f : laden ? Soaring.RiseLaden : Soaring.Rise);
    }

    private float Radius => Mathf.Clamp((column.Right - column.Left + 1) * 10f * 0.8f, 36f, 74f);

    private Vector2 Along(Vector2 at, IntVector2 tile, Vector2 to)
    {
        if (way == null || airways == null || !airways.Inside(tile)) return Custom.DirVec(at, to) * Soaring.Cruise;
        IntVector2 ahead = airways.Ahead(way, tile, 9);
        Vector2 aim = ahead == goal || ahead == tile ? to : room.MiddleOfTile(ahead);
        float speed = scared > 0 ? Soaring.Scared : leg == Leg.Pass && Mathf.Abs(to.x - at.x) < 170f && Mathf.Abs(to.y - at.y) < 70f ? Soaring.Skim : Soaring.Cruise;
        return Custom.DirVec(at, aim) * speed;
    }

    private void Turn()
    {
        float to = leg == Leg.Rise ? round + Mathf.PI / 2f : Mathf.Abs(mainBodyChunk.vel.x) < 0.6f ? Mathf.Cos(Heading) >= 0f ? 0f : Mathf.PI : mainBodyChunk.vel.x > 0f ? 0f : Mathf.PI;
        float off = Mathf.DeltaAngle(Heading * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        // Turning right round, it shows its belly rather than its tail.
        if (leg != Leg.Rise && Mathf.Abs(off) > 3f) off = Mathf.Cos(Heading) > 0f ? -Mathf.Abs(off) : Mathf.Abs(off);
        float turn = leg == Leg.Rise ? Mathf.Clamp(off * 0.3f, -0.18f, 0.18f) : Mathf.Clamp(off * 0.2f, -0.09f, 0.09f);
        Heading = Mathf.Repeat(Heading + turn, Mathf.PI * 2f);

        if (Rolling > 0)
        {
            Rolling--;
            Bank = (1f - Rolling / (float)Soaring.Roll) * Mathf.PI * 2f;
            if (Rolling == 0) Bank = 0f;
        }
        else Bank = Mathf.Lerp(Bank, Mathf.Clamp(turn * -7f, -0.5f, 0.5f), 0.1f);
        Pitch = Mathf.Lerp(Pitch, Mathf.Clamp(Mathf.Atan2(mainBodyChunk.vel.y, 4f) * 0.6f, -0.45f, 0.45f), 0.1f);
    }

    // The front and back follow its heading. Seen from the front, they are almost on top of each other.
    private void Straighten()
    {
        float length = Flying ? Mathf.Cos(Heading) * 18f : 16f;
        foreach (BodyChunkConnection connection in bodyChunkConnections) connection.distance = Mathf.Max(5f, Mathf.Abs(length));
        if (!Flying) return;
        Vector2 forward = new(length, Mathf.Sin(Pitch) * Mathf.Abs(length));
        bodyChunks[1].vel += (mainBodyChunk.pos + forward - bodyChunks[1].pos) * 0.15f;
        bodyChunks[2].vel += (mainBodyChunk.pos - forward - bodyChunks[2].pos) * 0.15f;
    }

    private bool InColumn(Vector2 at) => Mathf.Abs(at.x - (column.Left + column.Right + 1) * 10f) < Radius && at.y > column.Bottom * 20f && at.y < (column.Top - 8) * 20f && airways!.Columns.Length > 0;

    private void Head(Leg next, IntVector2 to)
    {
        leg = next;
        goal = to;
        way = airways!.Way(to);
        stuck = 0;
        stuckAt = mainBodyChunk.pos;
    }

    /// <summary>On to another updraft, or anywhere in the open if there is none.</summary>
    private void Next()
    {
        if (airways == null) return;
        IntVector2 tile = room.GetTilePosition(mainBodyChunk.pos);
        if (!airways.Inside(tile)) tile = new IntVector2(Mathf.Clamp(tile.x, 0, room.TileWidth - 1), Mathf.Clamp(tile.y, 0, room.TileHeight - 1));
        // Not the same one twice in a row, if it can be helped.
        foreach (int i in Enumerable.Range(0, airways.Columns.Length).OrderBy(i => (i == lastColumn ? 1f : 0f) + Random.value))
        {
            Airways.Column to = airways.Columns[i];
            if (airways.Into(to, tile) is not { } entry) continue;
            Head(Leg.Cross, entry);
            if (!airways.Easy(way!, tile, entry)) continue;
            column = to;
            lastColumn = i;
            return;
        }
        // Too low for all of them, so it has to flap up to the nearest.
        if (airways.Columns.Length > 0)
        {
            lastColumn = Enumerable.Range(0, airways.Columns.Length).OrderBy(i => Mathf.Abs(airways.Columns[i].Middle - tile.x) + 2 * Mathf.Abs(airways.Columns[i].Bottom - tile.y)).First();
            column = airways.Columns[lastColumn];
            Head(Leg.Cross, new IntVector2(column.Middle, Math.Max(4, column.Bottom + 4)));
        }
        else if (airways.Ledges.Count > 0) Head(Leg.Pass, airways.Ledges[Random.Range(0, airways.Ledges.Count)]);
    }

    private void StartRising()
    {
        leg = Leg.Rise;
        way = null;
        stuck = 0;
        stuckAt = mainBodyChunk.pos;
        float off = Mathf.Clamp((mainBodyChunk.pos.x - (column.Left + column.Right + 1) * 10f) / Radius, -1f, 1f);
        // Into the circle the way it is already going.
        round = Mathf.Acos(off) * (mainBodyChunk.vel.x > 0f ? -1f : 1f);

        List<IntVector2> ledges = airways!.From(column);
        if (ledges.Count > 0)
        {
            // By height first, so that the many places along the ground don't keep it down there.
            List<IntVector2>[] heights = ledges.GroupBy(l => l.y / 8).Select(g => g.ToList()).ToArray();
            for (int tries = 0; tries < 5; tries++)
            {
                List<IntVector2> chosen = heights[Random.Range(0, heights.Length)];
                goal = chosen[Random.Range(0, chosen.Count)];
                leaveAt = Mathf.Max(mainBodyChunk.pos.y + 60f, Soaring.Needed(goal.x - column.Middle, goal.y) * 20f);
                if (airways.Easy(airways.Way(goal), new IntVector2(column.Middle, Math.Min((int)(leaveAt / 20f), column.Top)), goal)) break;
            }
        }
        else
        {
            goal = new IntVector2(column.Middle, column.Top - 8);
            leaveAt = goal.y * 20f;
        }
    }

    private void GoHome()
    {
        int node = abstractCreature.spawnDen.room == room.abstractRoom.index ? abstractCreature.spawnDen.abstractNode : -1;
        foreach (ShortcutData cut in room.shortcuts)
            if (cut.shortCutType == ShortcutData.Type.CreatureHole && (node < 0 || cut.destNode == node))
            {
                Head(Leg.Home, cut.StartTile);
                return;
            }
    }

    private bool Enter(Vector2 den)
    {
        if (!Custom.DistLess(mainBodyChunk.pos, den, 24f)) return false;
        if (shortcutDelay == 0)
        {
            enteringShortCut = goal;
            room.climbableVines?.vines.Remove(this);
        }
        return true;
    }

    private void NoticeStuck(Vector2 at)
    {
        if (++stuck % 120 != 0) return;
        // Going round, it is often back where it was, only higher.
        if (leg == Leg.Rise ? Mathf.Abs(at.y - stuckAt.y) < 30f : Custom.DistLess(at, stuckAt, 40f))
        {
            if (leg == Leg.Home) GoHome();
            else Next();
        }
        stuckAt = at;
    }

    private void Carry()
    {
        foreach (AbstractCreature other in room.abstractRoom.creatures)
        {
            if (other.realizedCreature is not Player player) continue;
            bool on = player.animation == Player.AnimationIndex.VineGrab && player.vinePos?.vine == this && player.room == room;
            if (on && riders.Add(player))
            {
                foreach (BodyChunk chunk in bodyChunks) chunk.vel.y -= 2.5f;
                room.PlaySound(SoundID.Leaves, mainBodyChunk, false, 0.7f, 0.7f);
            }
            else if (!on && riders.Remove(player) && player.Consious && player.input[0].jmp && Rolling == 0) Launch(player);
            if (on) Seat(player);
        }
        riders.RemoveWhere(p => p.room != room || p.dead || p.slatedForDeletetion);
        if (riders.Count == 0)
        {
            Tired = Math.Max(0, Tired - 1);
            leaning = 0;
            return;
        }
        if (!Flying) return;

        Tired++;
        if (Tired == Soaring.Patience) room.PlaySound(SoundID.Cicada_Wings_TakeOff, mainBodyChunk, false, 0.8f, 0.5f);
        if (Shuddering && Tired % 14 == 0) room.PlaySound(SoundID.Leaves, mainBodyChunk, false, 0.9f, 1.3f + Random.value * 0.3f);
        if (Tired >= Soaring.Patience + Soaring.Warning) ThrowOff();
        else Heed();
    }

    // He lies along its back instead of hanging off it.
    private void Seat(Player player)
    {
        Vector2 seat = room.climbableVines.OnVinePos(player.vinePos);
        float behind = Mathf.Cos(Heading) >= 0f ? -13f : 13f;
        player.bodyChunks[0].vel += (seat + new Vector2(0f, 9f) - player.bodyChunks[0].pos) * 0.12f + mainBodyChunk.vel * 0.05f;
        player.bodyChunks[1].vel += (seat + new Vector2(behind, 5f) - player.bodyChunks[1].pos) * 0.12f + mainBodyChunk.vel * 0.05f;
    }

    // The game's own jump from a vine is only a push. This one is worth taking.
    private void Launch(Player player)
    {
        int x = player.input[0].x;
        player.bodyChunks[0].vel = new Vector2(mainBodyChunk.vel.x * 0.6f + x * 4f, Mathf.Max(0f, mainBodyChunk.vel.y) + 8f);
        player.bodyChunks[1].vel = player.bodyChunks[0].vel - new Vector2(0f, 1f);
        // Holding the button carries him higher, as with any other jump.
        player.jumpBoost = 6f;
        player.vineGrabDelay = Math.Max(player.vineGrabDelay, 14);
        foreach (BodyChunk chunk in bodyChunks) chunk.vel.y -= 3f;
        room.PlaySound(SoundID.Slugcat_Normal_Jump, player.mainBodyChunk);
    }

    private void Heed()
    {
        int x = riders.Select(r => r.input[0].x).FirstOrDefault(i => i != 0);
        leaning = x == 0 ? 0 : x == Math.Sign(leaning) ? leaning + x : x;
        if (leaned > 0) leaned--;
        if (Math.Abs(leaning) < Soaring.Lean || leaned > 0 || leg == Leg.Home || airways == null) return;
        int to = Math.Sign(leaning);
        // Already going that way.
        if (leg != Leg.Rise && Math.Sign(room.MiddleOfTile(goal).x - mainBodyChunk.pos.x) == to) return;

        leaned = 40;
        IntVector2 tile = room.GetTilePosition(mainBodyChunk.pos);
        // The highest ledge it can still make, and the nearest of those.
        foreach (IntVector2 ledge in airways.Below(tile, to).OrderByDescending(l => l.y / 4).ThenBy(l => Math.Abs(l.x - tile.x)).Take(4))
        {
            Leg before = leg;
            IntVector2 old = goal;
            float[,]? oldWay = way;
            Head(Leg.Pass, ledge);
            if (airways.Easy(way!, tile, ledge)) return;
            (leg, goal, way) = (before, old, oldWay);
        }
    }

    private void ThrowOff()
    {
        Rolling = Soaring.Roll;
        grudge = Soaring.Grudge;
        Tired = 0;
        room.PlaySound(SoundID.Cicada_Wings_TakeOff, mainBodyChunk, false, 1f, 0.7f);
        foreach (Player player in riders)
        {
            player.vineGrabDelay = 20;
            foreach (BodyChunk chunk in player.bodyChunks) chunk.vel = mainBodyChunk.vel * 0.5f + new Vector2(Random.Range(-1f, 1f), 3f);
        }
        riders.Clear();
    }

    public override void Violence(BodyChunk source, Vector2? directionAndMomentum, BodyChunk hitChunk, Appendage.Pos hitAppendage, DamageType type, float damage, float stunBonus)
    {
        base.Violence(source, directionAndMomentum, hitChunk, hitAppendage, type, damage, stunBonus);
        if (dead) return;
        scared = 320;
        grudge = Math.Max(grudge, Soaring.Grudge);
        if (leg != Leg.Home) way = null;
        if (leg == Leg.Rise) leg = Leg.Cross;
    }

    /// <summary>Reads the room once. Water counts as shut, because its wings can't get wet.</summary>
    private static Airways Survey(Room room)
    {
        int width = room.TileWidth, height = room.TileHeight;
        bool[,] shut = new bool[width, height], footing = new bool[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                Room.Tile tile = room.GetTile(x, y);
                shut[x, y] = tile.Terrain == Room.Tile.TerrainType.Solid || tile.Terrain == Room.Tile.TerrainType.Slope || tile.AnyWater;
                footing[x, y] = tile.Terrain == Room.Tile.TerrainType.Solid || tile.Terrain == Room.Tile.TerrainType.Floor;
            }
        return new Airways(shut, footing, room.updateList.OfType<Updraft>().Select(u => u.Tiles).Select(t => new Airways.Column(t.left, t.bottom, t.right, t.top)));
    }

    // Its back goes in with the room's vines.
    private void Offer()
    {
        if (room.climbableVines == null)
        {
            room.climbableVines = new ClimbableVinesSystem();
            room.AddObject(room.climbableVines);
        }
        if (!room.climbableVines.vines.Contains(this)) room.climbableVines.vines.Add(this);
    }

    public override void SpitOutOfShortCut(IntVector2 pos, Room newRoom, bool spitOutAllSticks)
    {
        base.SpitOutOfShortCut(pos, newRoom, spitOutAllSticks);
        Vector2 clear = newRoom.ShorcutEntranceHoleDirection(pos).ToVector2();
        for (int i = 0; i < bodyChunks.Length; i++)
        {
            bodyChunks[i].HardSetPosition(newRoom.MiddleOfTile(pos) + clear * (10f + (i == 1 ? 8f : i == 2 ? -8f : 0f)));
            bodyChunks[i].vel = clear * 6f;
        }
        Heading = clear.x < 0f ? Mathf.PI : 0f;
        surveyed = null;
        graphicsModule?.Reset();
    }

    public override void Destroy()
    {
        room?.climbableVines?.vines.Remove(this);
        base.Destroy();
    }

    // Its back always runs from left to right, whichever way it is facing, so a turn never swaps him round.
    int IClimbableVine.TotalPositions() => 3;
    Vector2 IClimbableVine.Pos(int index)
    {
        float along = (index - 1) * Back;
        return mainBodyChunk.pos + new Vector2(along, Height + Mathf.Sin(Pitch) * along * Mathf.Cos(Heading));
    }
    float IClimbableVine.Rad(int index) => 9f;
    float IClimbableVine.Mass(int index) => 4f;
    // It minds his weight in its own way.
    void IClimbableVine.Push(int index, Vector2 movement) { }
    void IClimbableVine.BeingClimbedOn(Creature crit) { }
    bool IClimbableVine.CurrentlyClimbable() => Flying && Rolling == 0 && grudge == 0 && !slatedForDeletetion && !inShortcut && !enteringShortCut.HasValue;
}
