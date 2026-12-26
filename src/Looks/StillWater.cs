using System.IO;
using Downstream.Futures;
using Downstream.History;
using UnityEngine;

namespace Downstream.Looks;

/// <summary>
/// Still Water, across the clouds from the East Wall and the east spire. She is whole for the Forebear. In the west future she stands dead and leaning,
/// and in the east one her upper wall is gone, because it is lying on the Middens. tools/still_water.py draws her.
/// </summary>
internal static class StillWater
{
    /// <summary>Nearer than any of the game's own, which start at 80, and behind the near clouds, which end at 40.</summary>
    private const float Depth = 62f;
    /// <summary>From the middle of the screen, with the camera level with the clouds.</summary>
    private static readonly Vector2 At = new(-250f, -330f);

    public static void Apply() => On.AboveCloudsView.ctor += AboveCloudsView_ctor;

    private static void AboveCloudsView_ctor(On.AboveCloudsView.orig_ctor orig, AboveCloudsView self, Room room, RoomSettings.RoomEffect effect)
    {
        orig(self, room, effect);
        if (!Seen(room.abstractRoom.name)) return;
        string look = Future.Of(room.game) switch { Tower.West => "leaning", Tower.East => "fallen", _ => "whole" };
        string picture = "downstream_stillwater_" + look;
        // Without its picture the room never finishes loading, and the game starts the day over and over.
        if (!File.Exists(AssetManager.ResolveFilePath(Path.Combine("Illustrations", picture + ".png"))))
        {
            Plugin.Log.LogError(picture + " is missing");
            return;
        }
        self.AddElement(new AboveCloudsView.DistantBuilding(self, picture, self.PosFromDrawPosAtNeutralCamPos(At, Depth), Depth, 35f));
    }

    /// <summary>The West Wall is her own side, so she can't be seen from there or from the west spire.</summary>
    private static bool Seen(string room) => room.StartsWith("DEWL_") || room.StartsWith("DSPR_E") || room == "DSPR_T02";
}
