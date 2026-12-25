using System.Linq;
using Downstream.History;
using Menu;
using UnityEngine;

namespace Downstream.Towers;

/// <summary>
/// The pictures between the Forebear's last moment at the lamp and the menu. SlugBase plays them from mod/slugbase/slideshows, one for each tower.
/// This adds what it can't do: the light grows and flickers, the other tower takes a moment to answer, and the dust and snow drift down.
/// </summary>
internal static class LampScene
{
    private const string Id = "Downstream_Lamp_";
    /// <summary>In pixels a second.</summary>
    private static readonly Vector2 Falling = new(-2.5f, -5f);

    public static void Apply() => On.Menu.SlideShowMenuScene.Update += Animate;

    /// <summary>Queues the pictures, and gives the process that shows them. If they didn't load, that is the menu.</summary>
    public static ProcessManager.ProcessID Next(ProcessManager manager, Tower tower)
    {
        SlideShow.SlideShowID show = new($"{Id}{tower}");
        if (show.Index < 0)
        {
            Plugin.Log.LogError($"The pictures for the {tower} lamp are missing");
            return ProcessManager.ProcessID.SlugcatSelect;
        }
        manager.nextSlideshow = show;
        return ProcessManager.ProcessID.SlideShow;
    }

    private static void Animate(On.Menu.SlideShowMenuScene.orig_Update orig, SlideShowMenuScene self)
    {
        orig(self);
        if (self.hidden || self.menu is not SlideShow show || !show.slideShowID.value.StartsWith(Id)) return;

        // The game starts every camera in the middle, and SlugBase adds the path after that, so it would lurch to where it should begin.
        if (self.cameraMovementPoints.Count > 2 && self.cameraMovementPoints[0] == Vector3.zero) self.cameraMovementPoints.RemoveAt(0);

        float t = show.inSceneTime, flicker = 0.93f + 0.07f * Mathf.PerlinNoise(Time.time * 2.5f, 0f);
        foreach (MenuDepthIllustration layer in self.depthIllustrations)
        {
            string name = layer.fileName.Split('-').Last().Trim();
            if (name is "motes") layer.pos += Falling / 40f;
            else if (name is "glow" or "glowback") layer.setAlpha = flicker * (layer.fileName.Contains("light") ? Mathf.Lerp(0.25f, 1f, Mathf.InverseLerp(0.1f, 0.4f, t)) : 1f);
            else if (name is "glowfar" or "spark") layer.setAlpha = flicker * Mathf.InverseLerp(0.36f, 0.5f, t);
        }

        // The menu has its own music, and this would go on under it.
        if (show.current == show.playList.Count - 1 && t > 0.82f) show.manager.musicPlayer?.song?.FadeOut(80f);
    }
}
