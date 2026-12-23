using System;
using System.Collections.Generic;
using UnityEngine;

namespace Downstream.Gate;

/// <summary>The key painted on a wall by the Forebear's descendants. Where a symbol has worn away, a smear marks its place in the order.</summary>
internal sealed class KeyPainting : UpdatableAndDeletable, IDrawable
{
    private const float Spacing = 46f;
    private static readonly Color Paint = new(0.72f, 0.3f, 0.16f);

    private readonly Vector2 middle;
    private readonly List<int> key;
    private readonly bool[] shows = new bool[KeyPattern.Length];

    public KeyPainting(Room room, Vector2 middle, int[] showing)
    {
        this.room = room;
        this.middle = middle;
        key = KeyPattern.For(room.game.GetStorySession.saveState);
        foreach (int place in showing) shows[place] = true;
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[KeyPattern.Length];
        for (int i = 0; i < KeyPattern.Length; i++)
        {
            // Hung a little crooked, always the same way in the same place.
            float tilt = ((int)middle.x / 20 * 5 + i * 11) % 9 - 4;
            sLeaser.sprites[i] = shows[i]
                ? new FSprite(KeyPattern.Sprite(key[i])) { scale = 0.8f, rotation = tilt }
                : new FSprite("pixel") { scaleX = 20f, scaleY = 2f, rotation = tilt * 4f };
        }
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        for (int i = 0; i < KeyPattern.Length; i++)
            sLeaser.sprites[i].SetPosition(middle + new Vector2((i - (KeyPattern.Length - 1) / 2f) * Spacing, 0f) - camPos);
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        Color paint = Color.Lerp(Paint, palette.fogColor, 0.15f);
        for (int i = 0; i < KeyPattern.Length; i++)
        {
            sLeaser.sprites[i].color = paint;
            sLeaser.sprites[i].alpha = shows[i] ? 0.9f : 0.45f;
        }
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner) =>
        GateTypes.Add(sLeaser, newContatiner ?? rCam.ReturnFContainer("Midground"));
}
