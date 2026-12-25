using System;
using UnityEngine;

namespace Downstream.Screens;

/// <summary>
/// Makes the camera change screens on time in this mod's regions.
/// The game looks ahead of the player, up to 40 pixels the way they have been pushing, and stays put for as long as that point is still on the screen they left.
/// Its own rooms hide that, because their screens overlap by about 340 pixels sideways. Ours are a whole screen apart.
/// So here a screen lasts to the edge of the picture, and once the player has gone past it the looking ahead stops.
/// </summary>
internal static class ScreenSwitch
{
    private static readonly string[] Regions = { "DGUT", "DMID", "DROT", "DSLU", "DWWL", "DEWL", "DCAN", "DSPR" };

    public static void Apply()
    {
        On.RoomCamera.CameraPositionDist += RoomCamera_CameraPositionDist;
        On.RoomCamera.GetCameraBestIndex += RoomCamera_GetCameraBestIndex;
    }

    /// <summary>The game counts only the middle 1024 pixels as on screen, however wide the picture is. Here it is the whole width.</summary>
    private static float RoomCamera_CameraPositionDist(On.RoomCamera.orig_CameraPositionDist orig, RoomCamera self, int camPos, Vector2 testPos, bool onlyInScreen, bool widescreen)
    {
        float distance = orig(self, camPos, testPos, onlyInScreen, widescreen);
        if (distance >= 0f || widescreen || !Ours(self) || !Shows(self, camPos, testPos)) return distance;
        return orig(self, camPos, testPos, false, false);
    }

    private static void RoomCamera_GetCameraBestIndex(On.RoomCamera.orig_GetCameraBestIndex orig, RoomCamera self)
    {
        if (self.followAbstractCreature?.realizedCreature is { inShortcut: false } creature && creature.room == self.room && Ours(self))
        {
            Vector2 at = creature.bodyChunks[0].pos * (RoomCamera.doubleZoomMode ? 2f : 1f);
            if (LeftBehind(self, at)) self.followCreatureInputForward = Vector2.zero;
        }
        orig(self);
    }

    /// <summary>Whether a point is off the current screen and on another.</summary>
    private static bool LeftBehind(RoomCamera camera, Vector2 at)
    {
        int screens = camera.room.cameraPositions.Length, now = camera.currentCameraPosition;
        if (now < 0 || now >= screens || Shows(camera, now, at)) return false;
        for (int i = 0; i < screens; i++)
            if (Shows(camera, i, at)) return true;
        return false;
    }

    private static bool Shows(RoomCamera camera, int screen, Vector2 at)
    {
        Vector2 corner = camera.room.cameraPositions[screen];
        // Pictures are 1400 wide, and the middle of them is shown. Up and down are the game's own numbers.
        float left = corner.x + (1400f - camera.sSize.x) / 2f;
        return at.x > left && at.x < left + camera.sSize.x && at.y > corner.y + 18f && at.y < corner.y + 18f + 768f;
    }

    private static bool Ours(RoomCamera camera) => camera.room?.world?.region is { } region && Array.IndexOf(Regions, region.name) >= 0;
}
