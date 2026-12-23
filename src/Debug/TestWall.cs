using System.Collections.Generic;
using RWCustom;

namespace Downstream.Debugging;

/// <summary>Milestone 4's test wall hangs off Outskirts until the West Wall has a region of its own.</summary>
internal static class TestWall
{
    public const string RoomName = "SU_WALLTEST";
    private const string ReturnRoom = "SU_C04";

    public static void Apply()
    {
        On.AbstractRoom.ExitIndex += AbstractRoom_ExitIndex;
    }

    // SU_C04 has no pipe to spare, so the wall's pipe leads there but nothing leads back.
    // Without this the game would look for the matching pipe, find none, and crash.
    private static int AbstractRoom_ExitIndex(On.AbstractRoom.orig_ExitIndex orig, AbstractRoom self, int targetRoom)
    {
        int exit = orig(self, targetRoom);
        if (exit >= 0 || self.name != ReturnRoom || self.connections.Length == 0) return exit;
        return self.world?.GetAbstractRoom(targetRoom)?.name == RoomName ? self.connections.Length - 1 : exit;
    }

    /// <summary>Sends the player there as if through a pipe, along with whatever he is holding.</summary>
    /// <returns>What went wrong, or nothing if it worked.</returns>
    public static string? Enter(RainWorldGame game)
    {
        AbstractRoom? wall = game.world.GetAbstractRoom(RoomName);
        if (wall == null) return "The test wall is only in Outskirts.";
        if (game.Players.Count == 0 || game.Players[0].realizedCreature is not Player { room: Room from } player) return "Wait until you are out of the pipe, then try again.";
        if (from.abstractRoom == wall) return "You are already there.";

        player.animation = Player.AnimationIndex.None;
        player.bodyMode = Player.BodyModeIndex.Default;
        player.enteringShortCut = null;

        // The same steps the game takes when someone enters a pipe.
        List<AbstractPhysicalObject> carried = player.abstractCreature.GetAllConnectedObjects();
        var vessel = new ShortcutHandler.ShortCutVessel(new IntVector2(0, 0), player, wall, 0) { entranceNode = 0 };
        foreach (AbstractPhysicalObject thing in carried)
        {
            if (thing.realizedObject == null) continue;
            if (thing.realizedObject is Creature creature)
            {
                creature.inShortcut = true;
                creature.inShortcutVessel = vessel;
            }
            from.RemoveObject(thing.realizedObject);
        }
        game.world.ActivateRoom(wall);
        game.shortcuts.betweenRoomsWaitingLobby.Add(vessel);
        return null;
    }
}
