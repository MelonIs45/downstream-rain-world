using UnityEngine;

namespace Downstream.Gate;

/// <summary>Markers that room settings use to place the key, the deep gate and the ending. The names are saved, so don't change them.</summary>
internal static class GateTypes
{
    /// <summary>All five symbols, on the wall of the tower.</summary>
    public static PlacedObject.Type Painting = null!;
    /// <summary>Three worn copies on the way down. Between them they show every symbol.</summary>
    public static PlacedObject.Type[] WornPaintings = null!;
    /// <summary>The door itself, as the tiles it fills.</summary>
    public static PlacedObject.Type DeepGate = null!;
    /// <summary>A spot to stand on to choose a symbol. A room needs six, counted from the left.</summary>
    public static PlacedObject.Type Symbol = null!;
    /// <summary>Tiles that end the Heir's story when he reaches them.</summary>
    public static PlacedObject.Type Ending = null!;
    /// <summary>Where a symbol of the key lights up in the last room. It needs five, counted from the top.</summary>
    public static PlacedObject.Type LastSymbol = null!;

    public static void Apply()
    {
        Painting = new PlacedObject.Type("DownstreamKeyPainting", true);
        WornPaintings = new[]
        {
            new PlacedObject.Type("DownstreamWornPainting1", true),
            new PlacedObject.Type("DownstreamWornPainting2", true),
            new PlacedObject.Type("DownstreamWornPainting3", true),
        };
        DeepGate = new PlacedObject.Type("DownstreamDeepGate", true);
        Symbol = new PlacedObject.Type("DownstreamGateSymbol", true);
        Ending = new PlacedObject.Type("DownstreamEnding", true);
        LastSymbol = new PlacedObject.Type("DownstreamLastSymbol", true);
        On.PlacedObject.GenerateEmptyData += PlacedObject_GenerateEmptyData;
        On.Room.Loaded += Room_Loaded;
    }

    private static void PlacedObject_GenerateEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
    {
        orig(self);
        if (self.type == DeepGate || self.type == Ending) self.data = new PlacedObject.GridRectObjectData(self);
    }

    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        orig(self);
        if (self.game is not { IsStorySession: true } game) return;
        bool heir = game.StoryCharacter == Slugcats.Heir;
        if (!heir && game.StoryCharacter != Slugcats.Forebear) return;

        foreach (PlacedObject placed in self.roomSettings.placedObjects)
        {
            if (!placed.active) continue;
            if (placed.type == DeepGate) self.AddObject(new DeepGate(self, ((PlacedObject.GridRectObjectData)placed.data).Rect));
            // His descendants painted the walls, so none of this is here in the Forebear's time.
            else if (heir && placed.type == Painting) self.AddObject(new KeyPainting(self, placed.pos, new[] { 0, 1, 2, 3, 4 }));
            else if (heir && placed.type == Ending) self.AddObject(new Ending(self, ((PlacedObject.GridRectObjectData)placed.data).Rect));
            else if (heir && System.Array.IndexOf(WornPaintings, placed.type) is >= 0 and int copy) self.AddObject(new KeyPainting(self, placed.pos, KeyPattern.WornCopies[copy]));
        }
    }

    /// <summary>Moves sprites into their layer, which every drawn thing here does the same way.</summary>
    public static void Add(RoomCamera.SpriteLeaser sLeaser, FContainer container)
    {
        foreach (FSprite sprite in sLeaser.sprites)
        {
            sprite.RemoveFromContainer();
            container.AddChild(sprite);
        }
    }

    public static Color Warm => new(1f, 0.9f, 0.66f);
}
