namespace Downstream.History;

/// <summary>Notes each spear the Forebear leaves in a wall, and forgets any that get pulled out.</summary>
internal static class SpearRecorder
{
    public static void Apply()
    {
        On.Spear.ChangeMode += Spear_ChangeMode;
        On.Spear.resetHorizontalBeamState += Spear_resetHorizontalBeamState;
    }

    private static ForebearHistory? RecordingFor(Room? room) =>
        room?.game is { IsStorySession: true } game && game.StoryCharacter == Slugcats.Forebear
            ? HistoryStore.Recording(game.GetStorySession.saveState)
            : null;

    private static void Spear_ChangeMode(On.Spear.orig_ChangeMode orig, Spear self, Weapon.Mode newMode)
    {
        // Spears already in the wall when a room loads arrive here too, but nobody has thrown them.
        bool thrownIntoWall = newMode == Weapon.Mode.StuckInWall
            && self.mode == Weapon.Mode.Thrown
            && self.thrownBy is Player;

        orig(self, newMode);

        // Without a rotation it forms no pole, and explosive spears never do. Throwing sets it too, so the tile is what says it stuck.
        if (!thrownIntoWall || self is ExplosiveSpear || !self.setRotation.HasValue || !self.stuckInWall.HasValue) return;

        var tile = self.room.GetTilePosition(self.stuckInWall.Value);
        RecordingFor(self.room)?.AddSpear(self.room.abstractRoom.name, tile.x, tile.y, self.abstractSpear.stuckInWallCycles >= 0);
    }

    // The game calls this only when something pulls a spear out of a wall.
    private static void Spear_resetHorizontalBeamState(On.Spear.orig_resetHorizontalBeamState orig, Spear self)
    {
        if (self.room != null && self.stuckInWall.HasValue)
        {
            var tile = self.room.GetTilePosition(self.stuckInWall.Value);
            RecordingFor(self.room)?.RemoveSpear(self.room.abstractRoom.name, tile.x, tile.y);
        }
        orig(self);
    }
}
