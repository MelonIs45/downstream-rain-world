using System;
using System.Collections.Generic;
using System.Linq;
using RWCustom;
using SlugBase.SaveData;

namespace Downstream.History;

/// <summary>What was left in one shelter. Items are kept as the text the game itself saves them as.</summary>
internal sealed class Stash
{
    public string Room = "";
    public List<string> Items = new();

    public Stash Copy() => new() { Room = Room, Items = new List<string>(Items) };
}

/// <summary>The shelters whose stashes this Heir has already come across, so they aren't filled twice.</summary>
internal sealed class FoundStashes
{
    // SlugBase matches keys by how they start, so no key may begin with another one.
    private const string Key = "downstream_found_stashes";

    public List<string> Rooms = new();

    public static FoundStashes In(SaveState save)
    {
        var data = save.miscWorldSaveData.GetSlugBaseData();
        if (data.TryGet(Key, out FoundStashes? found) && found != null) return found;

        found = new FoundStashes();
        data.Set(Key, found);
        return found;
    }
}

/// <summary>Notes what the Forebear leaves in each shelter, and lays it out again for the Heir.</summary>
internal static class StashKeeper
{
    public static void Apply()
    {
        On.RegionState.AdaptRegionStateToWorld += RegionState_AdaptRegionStateToWorld;
        On.Room.Loaded += Room_Loaded;
    }

    /// <summary>Things that would still be there centuries later. Food and living things would not.</summary>
    private static bool Lasts(AbstractPhysicalObject item) =>
        item.type == AbstractPhysicalObject.AbstractObjectType.Rock
        || item.type == AbstractPhysicalObject.AbstractObjectType.Spear
        || item.type == AbstractPhysicalObject.AbstractObjectType.ScavengerBomb
        || item.type == AbstractPhysicalObject.AbstractObjectType.Lantern
        || item.type == AbstractPhysicalObject.AbstractObjectType.VultureMask
        || item.type == AbstractPhysicalObject.AbstractObjectType.OverseerCarcass
        || item.type == AbstractPhysicalObject.AbstractObjectType.DataPearl
        || item.type == Gear.GearTypes.TetherSpool
        || item.type == Gear.GearTypes.SailSeed;

    // The game calls this whenever it stores a region: on hibernating, and on leaving through a gate.
    private static void RegionState_AdaptRegionStateToWorld(On.RegionState.orig_AdaptRegionStateToWorld orig, RegionState self, int playerShelter, int activeGate)
    {
        // First, because the game moves things about while it saves them.
        if (self.saveState.saveStateNumber == Slugcats.Forebear && self.world?.game != null) Record(self.saveState, self.world);
        orig(self, playerShelter, activeGate);
    }

    /// <summary>Records every shelter in the loaded region as it is now, including ones he has since emptied.</summary>
    public static void Record(SaveState forebear, World world)
    {
        ForebearHistory history = HistoryStore.Recording(forebear);
        for (int i = 0; i < world.NumberOfRooms; i++)
        {
            AbstractRoom room = world.GetAbstractRoom(world.firstRoomIndex + i);
            if (!room.shelter) continue;

            // Spears he left in walls have a record of their own.
            history.SetStash(room.name, room.entities.OfType<AbstractPhysicalObject>()
                .Where(item => Lasts(item) && !(item is AbstractSpear { stuckInWall: true } && history.HasSpear(room.name, item.pos.x, item.pos.y)))
                .Select(item => item.ToString()));
        }
    }

    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        orig(self);
        if (self.game is not { IsStorySession: true } game || game.StoryCharacter != Slugcats.Heir || !self.abstractRoom.shelter) return;

        SaveState save = game.GetStorySession.saveState;
        string name = self.abstractRoom.name;
        Stash? stash = HistoryStore.Inherited(save)?.Stashes.Find(s => string.Equals(s.Room, name, StringComparison.OrdinalIgnoreCase));
        if (stash == null) return;

        // Kept with the world, so dying puts the stash back along with everything else.
        FoundStashes found = FoundStashes.In(save);
        if (found.Rooms.Contains(name, StringComparer.OrdinalIgnoreCase)) return;
        found.Rooms.Add(name);

        foreach (string text in stash.Items)
        {
            AbstractPhysicalObject? item = SaveState.AbstractPhysicalObjectFromString(self.world, text);
            if (item == null) continue;

            // Room numbers and IDs belong to the Forebear's save, so give it new ones.
            IntVector2 tile = item.pos.Tile;
            if (!self.IsPositionInsideBoundries(tile) || self.GetTile(tile).Solid) tile = OpenTile(self);
            item.pos = new WorldCoordinate(self.abstractRoom.index, tile.x, tile.y, -1);
            item.ID = game.GetNewID();
            // One a scavenger stuck in the wall has worked loose by now.
            if (item is AbstractSpear spear) spear.stuckInWallCycles = 0;
            self.abstractRoom.AddEntity(item);
        }
        Plugin.Log.LogInfo($"The Heir found a stash of {stash.Items.Count} in {name}");
    }

    private static IntVector2 OpenTile(Room room)
    {
        for (int y = 1; y < room.TileHeight; y++)
            for (int x = 1; x < room.TileWidth; x++)
                if (room.GetTile(x, y).Terrain == Room.Tile.TerrainType.Air && room.GetTile(x, y - 1).Solid) return new IntVector2(x, y);
        return new IntVector2(room.TileWidth / 2, room.TileHeight / 2);
    }
}
