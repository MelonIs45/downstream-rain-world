using Downstream.Story;
using Menu;
using UnityEngine;

namespace Downstream.Screens;

/// <summary>The credits after the Heir's ending open on "Rain World Downstream". Any others keep the title they have.</summary>
internal static class CreditsTitle
{
    // The game's own title is 275 pixels high, and "Downpour" goes 40 lower. Ours sits where that word does.
    private static readonly Vector2 Title = new(683f, 404f), Under = new(683f, 259f);

    public static void Apply() => On.Menu.CreditsTextAndImage.ctor += CreditsTextAndImage_ctor;

    private static void CreditsTextAndImage_ctor(On.Menu.CreditsTextAndImage.orig_ctor orig, CreditsTextAndImage self, Menu.Menu menu, MenuObject owner, EndCredits.Stage stage, bool startFromBottom)
    {
        orig(self, menu, owner, stage, startFromBottom);
        if (stage != EndCredits.Stage.RainWorldLogo || !StoryScenes.IsEnding(menu.manager.oldProcess) || self.subObjects[0] is not MenuIllustration theirs) return;

        theirs.RemoveSprites();
        self.RemoveSubObject(theirs);
        // The game fades in whatever is first.
        MenuIllustration title = new(menu, self, "", "MainTitle", Title, true, true) { alpha = 0f, lastAlpha = 0f };
        self.subObjects.Add(title);
        self.subObjects.Add(new Word(menu, self, title) { alpha = 0f, lastAlpha = 0f });
    }

    /// <summary>The same lettering as the Workshop picture, drawn by tools/story_art/workshop.py. It appears along with the title.</summary>
    private sealed class Word : MenuIllustration
    {
        private readonly MenuIllustration title;

        public Word(Menu.Menu menu, MenuObject owner, MenuIllustration title) : base(menu, owner, "", "downstream_credits", Under, true, true) => this.title = title;

        public override void Update()
        {
            base.Update();
            alpha = title.alpha;
        }
    }
}
