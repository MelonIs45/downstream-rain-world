using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>Teaches the game to create, carry, throw and place the climbing gear.</summary>
internal static class GearHooks
{
    public static void Apply()
    {
        GearTypes.Register();
        On.AbstractPhysicalObject.Realize += AbstractPhysicalObject_Realize;
        On.Player.Grabability += Player_Grabability;
        On.Player.ThrowObject += Player_ThrowObject;
        On.PlacedObject.GenerateEmptyData += PlacedObject_GenerateEmptyData;
        On.Room.Loaded += Room_Loaded;
        On.ItemSymbol.SpriteNameForItem += ItemSymbol_SpriteNameForItem;
        ResinGrip.Apply();
        ResinMark.Apply();
        Drifting.Apply();
    }

    private static void AbstractPhysicalObject_Realize(On.AbstractPhysicalObject.orig_Realize orig, AbstractPhysicalObject self)
    {
        orig(self);
        if (self.realizedObject != null) return;
        if (self.type == GearTypes.TetherSpool) self.realizedObject = new TetherSpool(self);
        else if (self.type == GearTypes.SailSeed) self.realizedObject = new SailSeed(self);
        else if (self.type == GearTypes.ClingResin) self.realizedObject = new ClingResin(self);
        else if (self.type == GearTypes.DriftCell) self.realizedObject = new DriftCell(self);
    }

    private static Player.ObjectGrabability Player_Grabability(On.Player.orig_Grabability orig, Player self, PhysicalObject obj) =>
        obj is TetherSpool or SailSeed or ClingResin or DriftCell ? Player.ObjectGrabability.OneHand : orig(self, obj);

    private static void Player_ThrowObject(On.Player.orig_ThrowObject orig, Player self, int grasp, bool eu)
    {
        // Let go first, so the spool is free to fly.
        if (self.grasps[grasp]?.grabbed is TetherSpool spool && self.room != null)
        {
            self.ReleaseGrasp(grasp);
            self.dontGrabStuff = 15;
            spool.Throw(self);
            return;
        }
        if (self.grasps[grasp]?.grabbed is ClingResin && ResinGrip.Use(self, grasp, eu)) return;
        if (self.grasps[grasp]?.grabbed is DriftCell cell && self.room != null && cell.Use(self, grasp, eu)) return;
        orig(self, grasp, eu);
    }

    private static void PlacedObject_GenerateEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
    {
        orig(self);
        if (self.type == GearTypes.Updraft) self.data = new PlacedObject.GridRectObjectData(self);
    }

    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        // The game clears this while loading, so read it first.
        bool firstVisit = self.abstractRoom?.firstTimeRealized ?? false;
        orig(self);
        if (self.game == null) return;

        for (int i = 0; i < self.roomSettings.placedObjects.Count; i++)
        {
            PlacedObject placed = self.roomSettings.placedObjects[i];
            if (!placed.active) continue;
            if (placed.type == GearTypes.Updraft)
                self.AddObject(new Updraft(self, ((PlacedObject.GridRectObjectData)placed.data).Rect));
            else if (firstVisit && placed.type == GearTypes.PlacedTetherSpool) Place(self, GearTypes.TetherSpool, placed.pos);
            else if (firstVisit && placed.type == GearTypes.PlacedSailSeed) Place(self, GearTypes.SailSeed, placed.pos);
            else if (firstVisit && placed.type == GearTypes.PlacedClingResin) Place(self, GearTypes.ClingResin, placed.pos);
            else if (firstVisit && placed.type == GearTypes.PlacedDriftCell && !Taken(self, i)) Place(self, GearTypes.DriftCell, placed.pos).unrecognizedAttributes = DriftCell.AsPlaced(i);
        }
        RopeStore.HangRopesIn(self);
    }

    // The room turns these into real objects once it finishes loading.
    private static AbstractPhysicalObject Place(Room room, AbstractPhysicalObject.AbstractObjectType type, Vector2 pos)
    {
        AbstractPhysicalObject made = Create(room, type, pos);
        room.abstractRoom.AddEntity(made);
        return made;
    }

    private static bool Taken(Room room, int index) =>
        room.game.session is StoryGameSession story && story.saveState.ItemConsumed(room.world, false, room.abstractRoom.index, index);

    public static AbstractPhysicalObject Create(Room room, AbstractPhysicalObject.AbstractObjectType type, Vector2 pos) =>
        new(room.world, type, null, room.GetWorldCoordinate(pos), room.game.GetNewID());

    private static string ItemSymbol_SpriteNameForItem(On.ItemSymbol.orig_SpriteNameForItem orig, AbstractPhysicalObject.AbstractObjectType itemType, int intData)
    {
        if (itemType == GearTypes.TetherSpool) return "Symbol_Rock";
        if (itemType == GearTypes.SailSeed) return "Symbol_DangleFruit";
        if (itemType == GearTypes.ClingResin) return "Symbol_SlimeMold";
        if (itemType == GearTypes.DriftCell) return "Symbol_Pearl";
        return orig(itemType, intData);
    }
}
