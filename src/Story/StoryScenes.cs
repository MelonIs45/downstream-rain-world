using System.Linq;
using Menu;
using UnityEngine;

namespace Downstream.Story;

/// <summary>
/// The painted scenes: both openings, the Forebear lighting the lamp, and the Heir's ending. SlugBase plays them from mod/slugbase/slideshows, and starts the openings by itself.
/// This adds what it can't do: lights that grow and flicker, a path that draws itself, sparks that rise, and dust, snow and rain that fall. It goes by the names of the layers.
/// </summary>
internal static class StoryScenes
{
    private const string Prefix = "Downstream_";
    /// <summary>In pixels a second.</summary>
    private static readonly Vector2 Falling = new(-2.5f, -5f), Rising = new(0f, 11f);
    /// <summary>
    /// Rain and wind never stop, so their pictures repeat after this far, in pixels, and are put back by as much. The size, the corner and the lean of the rain are the ones in tools/story_art/scene.py.
    /// </summary>
    private static readonly Vector2 Rain = new(-140f, -840f), Wind = new(1494f, 0f), Rushing = new(0f, 840f), Corner = new(-64f, -36f);

    public static void Apply() => On.Menu.SlideShowMenuScene.Update += Animate;

    /// <summary>Queues a scene, and gives the process that shows it. If it didn't load, that is whatever comes after it.</summary>
    public static ProcessManager.ProcessID Next(ProcessManager manager, string scene, ProcessManager.ProcessID after)
    {
        SlideShow.SlideShowID show = new(Prefix + scene);
        if (show.Index < 0)
        {
            Plugin.Log.LogError($"The pictures for {scene} are missing");
            return after;
        }
        manager.nextSlideshow = show;
        return ProcessManager.ProcessID.SlideShow;
    }

    public static bool IsEnding(MainLoopProcess? process) => process is SlideShow show && show.slideShowID.value.StartsWith(Prefix + "Ending");

    private static void Animate(On.Menu.SlideShowMenuScene.orig_Update orig, SlideShowMenuScene self)
    {
        orig(self);
        if (self.hidden || self.menu is not SlideShow show || !show.slideShowID.value.StartsWith(Prefix)) return;

        // The game starts every camera in the middle, and SlugBase adds the path after that, so it would lurch to where it should begin.
        if (self.cameraMovementPoints.Count > 2 && self.cameraMovementPoints[0] == Vector3.zero) self.cameraMovementPoints.RemoveAt(0);

        float t = show.inSceneTime, flicker = 0.93f + 0.07f * Mathf.PerlinNoise(Time.time * 2.5f, 0f);
        foreach (MenuDepthIllustration layer in self.depthIllustrations)
        {
            string name = layer.fileName.Split('-').Last().Trim();
            // The moment a lamp catches.
            bool catches = layer.fileName.StartsWith("light ") || layer.fileName.StartsWith("the lamp ");
            switch (name)
            {
                case "motes": layer.pos += Falling / 40f; break;
                case "rain" or "rain far":
                    Loop(layer, Rain, name == "rain" ? 42 : 64, layer.pos.y <= Corner.y + Rain.y);
                    break;
                case "rushing": Loop(layer, Rushing, 34, layer.pos.y >= Corner.y); break;
                case "wind": Loop(layer, Wind, 100, layer.pos.x >= Corner.x); break;
                case "bubbles": layer.pos += 2f * Rising / 40f; break;
                case "glow" or "glowback" or "patchglow": layer.setAlpha = flicker * (catches ? Mathf.Lerp(0.25f, 1f, Mathf.InverseLerp(0.1f, 0.4f, t)) : 1f); break;
                case "glowfar" or "spark": layer.setAlpha = flicker * Mathf.InverseLerp(0.36f, 0.5f, t); break;
                case "way": layer.setAlpha = Mathf.InverseLerp(0.12f, 0.4f, t); break;
                case "wayglow": layer.setAlpha = flicker * Mathf.InverseLerp(0.2f, 0.55f, t); break;
                case "old sparks" or "young sparks" or "rising": layer.pos += (name == "rising" ? 2f : 1f) * Rising / 40f; layer.setAlpha = Mathf.Lerp(1f, 0.15f, Mathf.InverseLerp(0.35f, 1f, t)); break;
            }
        }

        // What comes next has its own sound, and this would go on under it.
        if (show.current == show.playList.Count - 1 && t > 0.82f) show.manager.musicPlayer?.song?.FadeOut(80f);
    }

    /// <summary>Moves a layer on. Once it has gone the whole way, which takes this many ticks, it jumps back to where it looks the same.</summary>
    private static void Loop(MenuDepthIllustration layer, Vector2 way, int ticks, bool atEnd)
    {
        if (atEnd)
        {
            layer.pos -= way;
            layer.lastPos -= way;
        }
        layer.pos += way / ticks;
    }
}
