namespace Downstream.Gear;

/// <summary>Takes a slugcat's weight away while he holds a burning drift cell.</summary>
internal static class Drifting
{
    private const float Weight = 0.9f;

    public static void Apply() => On.Player.Update += Player_Update;

    private static void Player_Update(On.Player.orig_Update orig, Player self, bool eu)
    {
        if (DriftCell.HeldLit(self) != null)
        {
            // With Downpour or The Watcher the game sets the first of these from the second, and brings his weight back by itself.
            self.SetLocalGravity(Drift.Gravity);
            self.customPlayerGravity = Drift.Gravity;
            if (InAir(self))
                foreach (BodyChunk chunk in self.bodyChunks)
                {
                    chunk.vel.y = Drift.Vertical(chunk.vel.y);
                    SailSeed.KeepInRoom(self.room, chunk);
                }
        }
        // Without them nothing else ever touches it.
        else if (!ModManager.MSC && !ModManager.Watcher && self.gravity < Weight) self.SetLocalGravity(Weight);
        orig(self, eu);
    }

    private static bool InAir(Player player) =>
        (player.bodyMode == Player.BodyModeIndex.Default || player.bodyMode == Player.BodyModeIndex.WallClimb)
        && !player.enteringShortCut.HasValue && player.bodyChunks[0].ContactPoint.y >= 0 && player.bodyChunks[1].ContactPoint.y >= 0;
}
