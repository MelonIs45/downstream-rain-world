using Menu;
using UnityEngine;

namespace Downstream.CampaignMenu;

/// <summary>
/// After the ending, the campaign menu shows the Heir the way the game shows its own slugcats once they have ascended.
/// It is the Monk's picture, which the player already has, repainted in the Heir's colours while the game runs.
/// </summary>
internal static class AscendedHeir
{
    private const string Scene = "Downstream_Ghost_Heir";

    // From the darkest parts of the Monk's picture to the brightest.
    private static readonly Color[] Colours = { Color.black, new(0.34f, 0.14f, 0.06f), new(0.84f, 0.41f, 0.12f), new(1f, 0.62f, 0.2f), new(1f, 0.8f, 0.36f) };
    private static readonly Color TailTip = new(0.24f, 0.11f, 0.07f);

    public static void Apply()
    {
        On.Menu.SlugcatSelectMenu.SlugcatPage.AddImage += SlugcatPage_AddImage;
    }

    private static void SlugcatPage_AddImage(On.Menu.SlugcatSelectMenu.SlugcatPage.orig_AddImage orig, SlugcatSelectMenu.SlugcatPage self, bool ascended)
    {
        orig(self, ascended);
        if (self.slugcatImage?.sceneID?.value != Scene) return;
        foreach (MenuDepthIllustration layer in self.slugcatImage.depthIllustrations) Repaint(layer, layered: true);
        foreach (MenuIllustration picture in self.slugcatImage.flatIllustrations) Repaint(picture, layered: false);
    }

    private static void Repaint(MenuIllustration picture, bool layered)
    {
        // Under a name of its own, because the Monk's page can be showing the original at the same time.
        string name = "downstream heir " + System.IO.Path.GetFileName(picture.fileName);
        if (Futile.atlasManager.GetAtlasWithName(name) == null)
        {
            Texture2D original = picture.texture;
            int width = original.width, height = original.height;
            Color[] pixels = original.GetPixels();
            // The lower half of a layer isn't a picture. It holds how far away each part is, for the blur.
            int from = layered ? height / 2 : 0;
            bool slugcat = !picture.fileName.EndsWith("bkg");
            // Where his tail begins to darken and where it is darkest, as parts of the height. The flat picture has empty space below him.
            float tailTop = 0.42f, tailEnd = layered ? 0.08f : 0.25f;
            for (int y = from; y < height; y++)
            {
                float tail = slugcat ? 0.8f * Mathf.InverseLerp(tailTop, tailEnd, (y - from) / (float)(height - from)) : 0f;
                for (int x = 0; x < width; x++)
                {
                    Color old = pixels[y * width + x];
                    if (old.a == 0f) continue;
                    Color painted = Shade(old.grayscale);
                    painted = Color.Lerp(painted, TailTip * old.grayscale, tail);
                    painted.a = old.a;
                    pixels[y * width + x] = painted;
                }
            }
            var copy = new Texture2D(width, height, TextureFormat.ARGB32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = original.filterMode };
            copy.SetPixels(pixels);
            copy.Apply();
            HeavyTexturesCache.LoadAndCacheAtlasFromTexture(name, copy, false);
        }
        picture.sprite.element = Futile.atlasManager.GetElementWithName(name);
    }

    private static Color Shade(float brightness)
    {
        float at = Mathf.Clamp01(brightness) * (Colours.Length - 1);
        int below = Mathf.Min((int)at, Colours.Length - 2);
        return Color.Lerp(Colours[below], Colours[below + 1], at - below);
    }
}
