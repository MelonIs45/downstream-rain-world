using System.Collections.Generic;
using System.Linq;
using Downstream.Gear;
using RWCustom;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Downstream.Creatures;

/// <summary>
/// What a linewalker wants: a rope if there is one, or else a pole, then a rest. It goes home for the rain.
/// Someone hanging from the line it is eating makes it stiffen, and then come for him. On a rope it stays put and hauls him in.
/// </summary>
internal sealed class LinewalkerAI : ArtificialIntelligence
{
    private readonly LinewalkerBody walker;
    private List<Line> poles = new();
    private Line? last;
    private int chewed;
    private int rest;
    private int onTheWay;
    private int warning;
    private int anger;
    private int look;
    private int wander;

    /// <summary>What it is eating, or on its way to eat.</summary>
    public Line? Meal { get; private set; }

    /// <summary>It has got there.</summary>
    public bool AtMeal { get; private set; }

    /// <summary>The slugcat it is after, if any.</summary>
    public Player? Target { get; private set; }

    /// <summary>It has noticed him, and is about to move.</summary>
    public bool Stiff => warning > 0;
    public bool Angry => anger > 0 && warning == 0;

    /// <summary>On its way to a rope, or home.</summary>
    public bool Hurrying { get; private set; }

    /// <summary>The rain is coming.</summary>
    public bool GoingHome { get; private set; }

    public LinewalkerAI(AbstractCreature creature, World world) : base(creature, world)
    {
        walker = (LinewalkerBody)creature.realizedCreature;
        walker.AI = this;
        AddModule(new StandardPather(this, world, creature));
        pathFinder.stepsPerFrame = 15;
        AddModule(new RainTracker(this));
        AddModule(new DenFinder(this, creature));
    }

    public override void NewRoom(Room room)
    {
        base.NewRoom(room);
        poles = Line.Poles(room);
        Drop();
        Calm();
    }

    public override bool WantToStayInDenUntilEndOfCycle() => rainTracker.Utility() > 0.01f;

    // This drives the danger music.
    public override float CurrentPlayerAggression(AbstractCreature player) => Target != null && Target.abstractCreature == player ? 1f : 0f;

    public override void Update()
    {
        base.Update();
        if (walker.room == null) return;

        Hurrying = GoingHome = false;
        if (rainTracker.Utility() > 0.3f && denFinder.GetDenPosition() is WorldCoordinate den)
        {
            Drop();
            Calm();
            Hurrying = GoingHome = true;
            creature.abstractAI.SetDestination(den);
            return;
        }

        Guard();
        if (Angry)
        {
            if (Meal?.Rope == null || !AtMeal) Hunt();
            else Eat();
            return;
        }
        if (Stiff)
        {
            if (AtMeal) Meal?.Rope?.Shudder();
            return;
        }

        if (--look <= 0)
        {
            look = 40;
            Choose();
        }
        if (Meal == null)
        {
            Stroll();
            return;
        }

        if (!AtMeal)
        {
            Hurrying = Meal.Rope != null;
            creature.abstractAI.SetDestination(walker.room.GetWorldCoordinate(Meal.Seat));
            AtMeal = Custom.DistLess(walker.mainBodyChunk.pos, walker.room.MiddleOfTile(Meal.Seat), 30f);
            if (Meal.Gone || ++onTheWay > 2400) Drop();
            return;
        }
        Eat();
    }

    /// <summary>Watches its dinner.</summary>
    private void Guard()
    {
        if (warning > 0) warning--;
        if (anger > 0 && warning == 0) anger--;

        if (Meal != null && (AtMeal || Target != null))
            foreach (AbstractCreature player in walker.room.game.Players)
            {
                if (player.realizedCreature is not Player thief || thief.room != walker.room || !Meal.Holds(thief)) continue;
                if (Target == null) Notice(thief);
                if (Target == thief) anger = Mathf.Max(anger, Dinner.Patience);
                break;
            }
        if (anger == 0 || Target == null || Target.dead || Target.room != walker.room) Calm();
    }

    private void Notice(Player thief)
    {
        Target = thief;
        warning = Dinner.Warning;
        walker.room.PlaySound(SoundID.Big_Spider_Jump_Warning_Rustle, walker.mainBodyChunk, false, 1f, 0.75f);
    }

    /// <summary>Hit by something he threw. It comes for him wherever he is.</summary>
    public void Provoke(Player by)
    {
        if (by.room != walker.room) return;
        if (Target == null) Notice(by);
        Target = by;
        anger = Dinner.Grudge;
        AtMeal = false;
    }

    public void Calm()
    {
        Target = null;
        anger = warning = 0;
    }

    private void Hunt()
    {
        AtMeal = false;
        if (Target != null) creature.abstractAI.SetDestination(Nearest(Target.abstractCreature.pos));
        // Back to where it was, once this is over.
        if (Meal != null) onTheWay = 0;
    }

    /// <summary>He may be hanging somewhere it can't stand, so it makes for the closest place it can.</summary>
    private WorldCoordinate Nearest(WorldCoordinate there)
    {
        if (pathFinder.CoordinateReachable(there)) return there;
        for (int away = 1; away < 4; away++)
            foreach (IntVector2 way in Custom.eightDirections)
            {
                WorldCoordinate beside = there + way * away;
                if (pathFinder.CoordinateReachable(beside)) return beside;
            }
        return there;
    }

    private void Choose()
    {
        if (Meal?.Rope != null && !Meal.Gone) return;

        // A fresh rope beats anything. The Forebear's old ones are too tough.
        Line? rope = walker.room.updateList.OfType<HangingRope>().Where(r => r.Edible && !r.slatedForDeletetion)
            .Select(r => new Line(r)).Where(CanReach).OrderBy(Away).FirstOrDefault();
        if (rope != null)
        {
            Take(rope);
            return;
        }
        if (Meal != null || rest > 0) return;
        // One of the closest few, so that it doesn't cross the whole room each time, and never the same twice running.
        List<Line> near = poles.Where(p => p != last && CanReach(p)).OrderBy(Away).Take(5).ToList();
        if (near.Count > 0) Take(near[Random.Range(0, near.Count)]);
    }

    private bool CanReach(Line line) => pathFinder.CoordinateReachableAndGetbackable(walker.room.GetWorldCoordinate(line.Seat));
    private float Away(Line line) => line.Seat.FloatDist(creature.pos.Tile);

    private void Take(Line line)
    {
        Meal = line;
        AtMeal = false;
        chewed = onTheWay = 0;
    }

    /// <summary>Finished with it, or it never got there.</summary>
    private void Drop()
    {
        last = Meal;
        Meal = null;
        AtMeal = false;
        rest = Dinner.Rest;
        wander = 0;
    }

    private void Eat()
    {
        if (Meal == null) return;
        creature.abstractAI.SetDestination(walker.room.GetWorldCoordinate(Meal.Seat));
        chewed++;
        if (chewed % 24 == 0) walker.room.PlaySound(SoundID.Slugcat_Bite_Dangle_Fruit, walker.mainBodyChunk, false, 0.45f, 0.55f + Random.value * 0.15f);
        if (Meal.Rope is HangingRope rope)
        {
            if (!rope.Reel(Angry ? Dinner.Hauling : Dinner.Reeling))
            {
                RopeStore.TakeDown(walker.room, rope);
                Drop();
            }
        }
        else if (chewed > Dinner.Meal) Drop();
    }

    private void Stroll()
    {
        if (rest > 0) rest--;
        if (--wander > 0) return;
        WorldCoordinate somewhere = new(walker.room.abstractRoom.index, Random.Range(0, walker.room.TileWidth), Random.Range(0, walker.room.TileHeight), -1);
        if (!pathFinder.CoordinateReachableAndGetbackable(somewhere)) return;
        creature.abstractAI.SetDestination(somewhere);
        wander = Random.Range(200, 500);
    }
}
