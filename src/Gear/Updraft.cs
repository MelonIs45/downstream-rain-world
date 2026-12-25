using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>A column of rising air. It lifts anyone holding a sail seed open, and does nothing else.</summary>
internal sealed class Updraft : UpdatableAndDeletable, IDrawable
{
    private readonly float left, bottom, right, top;

    /// <summary>All four edges are included.</summary>
    public IntRect Tiles { get; }

    private readonly Vector2[] pos;
    private readonly Vector2[] lastPos;
    private readonly float[] speed;

    /// <param name="tiles">All four edges are included.</param>
    public Updraft(Room room, IntRect tiles)
    {
        this.room = room;
        Tiles = tiles;
        left = tiles.left * 20f;
        bottom = tiles.bottom * 20f;
        right = (tiles.right + 1) * 20f;
        top = (tiles.top + 1) * 20f;

        // Enough streaks to see where the air rises without hiding what is behind it.
        int streaks = Mathf.Clamp((int)((right - left) * (top - bottom) / 9000f), 8, 60);
        pos = new Vector2[streaks];
        lastPos = new Vector2[streaks];
        speed = new float[streaks];
        for (int i = 0; i < streaks; i++)
        {
            pos[i] = lastPos[i] = new Vector2(Random.Range(left, right), Random.Range(bottom, top));
            speed[i] = Random.Range(5f, 10f);
        }
    }

    /// <summary>The strongest updraft at a point, from 0 to 1.</summary>
    public static float LiftAt(Room room, Vector2 at)
    {
        float strongest = 0f;
        foreach (UpdatableAndDeletable thing in room.updateList)
        {
            if (thing is Updraft draft)
                strongest = Mathf.Max(strongest, Glide.Lift(at.x, at.y, draft.left, draft.bottom, draft.right, draft.top));
        }
        return strongest;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        for (int i = 0; i < pos.Length; i++)
        {
            lastPos[i] = pos[i];
            pos[i] += new Vector2(Mathf.Sin(pos[i].y * 0.02f + i) * 0.8f, speed[i]);
            if (pos[i].y > top || room.GetTile(pos[i]).Solid)
                pos[i] = lastPos[i] = new Vector2(Random.Range(left, right), bottom);
        }
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[pos.Length];
        for (int i = 0; i < pos.Length; i++) sLeaser.sprites[i] = new FSprite("pixel") { scaleX = 1.5f, scaleY = speed[i] * 3.5f };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        for (int i = 0; i < pos.Length; i++)
        {
            Vector2 at = Vector2.Lerp(lastPos[i], pos[i], timeStacker);
            FSprite streak = sLeaser.sprites[i];
            streak.x = at.x - camPos.x;
            streak.y = at.y - camPos.y;
            streak.rotation = Mathf.Cos(at.y * 0.02f + i) * 6f;
            // Fade in at the bottom and out at the top.
            streak.alpha = 0.3f * Mathf.InverseLerp(bottom, bottom + 80f, at.y) * Mathf.InverseLerp(top, top - 120f, at.y);
        }
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        // Lighter than a dark sky, darker than a pale one.
        bool paleSky = palette.skyColor.grayscale > 0.55f;
        Color streak = Color.Lerp(palette.skyColor, paleSky ? Color.black : Color.white, paleSky ? 0.45f : 0.6f);
        foreach (FSprite sprite in sLeaser.sprites) sprite.color = streak;
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
    {
        newContatiner ??= rCam.ReturnFContainer("Background");
        foreach (FSprite sprite in sLeaser.sprites)
        {
            sprite.RemoveFromContainer();
            newContatiner.AddChild(sprite);
        }
    }
}
