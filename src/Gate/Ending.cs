using RWCustom;
using UnityEngine;

namespace Downstream.Gate;

/// <summary>What lies past the deep gate. Light gathers as the Heir comes near, and reaching it ends his story. A stand-in until the real ending scene.</summary>
internal sealed class Ending : UpdatableAndDeletable
{
    private const float FadeSeconds = 5f;

    private readonly IntRect tiles;
    private readonly Vector2 middle;
    private LightSource? light;
    private bool over;

    public Ending(Room room, IntRect tiles)
    {
        this.room = room;
        this.tiles = tiles;
        middle = new Vector2((tiles.left + tiles.right + 1) * 10f, (tiles.bottom + tiles.top + 1) * 10f);
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        float nearest = float.MaxValue;
        foreach (AbstractCreature abstractPlayer in room.game.Players)
        {
            if (abstractPlayer.realizedCreature is not Player { dead: false } player || player.room != room) continue;
            nearest = Mathf.Min(nearest, Vector2.Distance(player.mainBodyChunk.pos, middle));
            IntVector2 at = room.GetTilePosition(player.mainBodyChunk.pos);
            if (!over && at.x >= tiles.left && at.x <= tiles.right && at.y >= tiles.bottom && at.y <= tiles.top) End();
        }

        if (light == null || light.slatedForDeletetion || light.room != room)
        {
            light = new LightSource(middle, false, GateTypes.Warm, this) { requireUpKeep = true };
            room.AddObject(light);
        }
        float near = over ? 1f : Mathf.InverseLerp(900f, 60f, nearest);
        light.stayAlive = true;
        light.setRad = 120f + 700f * near;
        light.setAlpha = 0.35f + 0.65f * near;
    }

    private void End()
    {
        over = true;
        RainWorldGame game = room.game;
        // Something else is already taking the player away.
        if (game.manager.upcomingProcess != null) return;
        Plugin.Log.LogInfo("The Heir ascends");
        room.PlaySound(SoundID.SS_AI_Give_The_Mark_Boom, middle, 0.6f, 0.5f);

        // The same steps as the game's own ascension, without its slideshow of another slugcat.
        RainWorldGame.BeatGameMode(game, true);
        // Without Downpour the game passes no data on to the statistics, and they open as an empty screen with no way out.
        game.manager.statsAfterCredits = ModManager.MSC;
        game.manager.RequestMainProcessSwitch(ProcessManager.ProcessID.Credits, FadeSeconds);
    }
}
