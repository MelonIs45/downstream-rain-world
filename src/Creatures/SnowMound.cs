using RWCustom;
using UnityEngine;

namespace Downstream.Creatures;

/// <summary>The snow over a rimecoat: a low hump that rises and falls a little as it breathes, and shakes before it lunges.</summary>
internal sealed class SnowMound : UpdatableAndDeletable, IDrawable
{
    private const int Columns = 10;
    private const float HalfWidth = 40f;
    private const float Height = 19f;

    private readonly RimecoatAmbush ambush;
    private Vector2 foot;
    private float breath;
    private float lastBreath;
    private float shown;
    private float lastShown;

    public SnowMound(RimecoatAmbush ambush)
    {
        this.ambush = ambush;
        room = ambush.Lizard.room;
        Settle();
        lastShown = shown = ambush.Depth;
    }

    private int Facing => ambush.Lizard.bodyChunks[0].pos.x >= ambush.Lizard.bodyChunks[2].pos.x ? 1 : -1;

    /// <summary>Where its breath comes out.</summary>
    public Vector2 Nose => foot + new Vector2(Facing * 28f, 13f);

    private void Settle()
    {
        Vector2 body = ambush.Lizard.bodyChunks[1].pos;
        foot = new Vector2(body.x, room.MiddleOfTile(body).y - 10f);
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        lastShown = shown;
        lastBreath = breath;
        if (ambush.Lizard.room != room || ambush.Depth <= 0f)
        {
            Destroy();
            return;
        }
        Settle();
        shown = ambush.Depth;
        breath += 1f / 120f;
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        var triangles = new TriangleMesh.Triangle[Columns * 2];
        for (int i = 0; i < Columns; i++)
        {
            triangles[i * 2] = new TriangleMesh.Triangle(i * 2, i * 2 + 1, i * 2 + 2);
            triangles[i * 2 + 1] = new TriangleMesh.Triangle(i * 2 + 1, i * 2 + 2, i * 2 + 3);
        }
        sLeaser.sprites = new FSprite[] { new TriangleMesh("Futile_White", triangles, true) };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        var snow = (TriangleMesh)sLeaser.sprites[0];
        float height = Height * Mathf.Lerp(lastShown, shown, timeStacker) * (1f + 0.08f * Mathf.Sin(Mathf.Lerp(lastBreath, breath, timeStacker) * Mathf.PI * 2f));
        Vector2 at = foot - camPos;
        if (ambush.AboutToStrike) at += new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(0f, 2f));
        for (int i = 0; i <= Columns; i++)
        {
            float across = i / (float)Columns * 2f - 1f;
            // Higher over its shoulders than its tail, and never quite smooth.
            float hump = Mathf.Pow(Mathf.Cos(across * Mathf.PI * 0.5f), 0.8f) * (1f + 0.25f * across * Facing) + (i % 3 == 1 ? 0.06f : 0f);
            if (i == 0 || i == Columns) hump = 0f;
            snow.MoveVertice(i * 2, at + new Vector2(across * HalfWidth, -3f));
            snow.MoveVertice(i * 2 + 1, at + new Vector2(across * HalfWidth, height * hump));
        }
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        Color top = Powder.Snow(palette), bottom = Color.Lerp(top, palette.blackColor, 0.35f);
        var snow = (TriangleMesh)sLeaser.sprites[0];
        for (int i = 0; i < snow.verticeColors.Length; i++) snow.verticeColors[i] = i % 2 == 0 ? bottom : top;
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
    {
        newContatiner ??= rCam.ReturnFContainer("Items");
        sLeaser.sprites[0].RemoveFromContainer();
        newContatiner.AddChild(sLeaser.sprites[0]);
    }
}

/// <summary>A soft bit of steam that rises, spreads and fades. This is what gives a buried rimecoat away.</summary>
internal sealed class BreathPuff : CosmeticSprite
{
    private const float LifeTime = 110f;
    private float age;
    private float lastAge;

    public BreathPuff(Vector2 nose)
    {
        pos = lastPos = nose + Custom.RNV() * 2f;
        vel = new Vector2(Random.Range(-0.15f, 0.15f), Random.Range(0.7f, 1f));
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        vel *= 0.985f;
        lastAge = age;
        age += 1f / LifeTime;
        if (age >= 1f) Destroy();
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new[] { new FSprite("Futile_White") { shader = rCam.room.game.rainWorld.Shaders["FlatLight"] } };
        AddToContainer(sLeaser, rCam, rCam.ReturnFContainer("Foreground"));
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        float now = Mathf.Lerp(lastAge, age, timeStacker);
        FSprite puff = sLeaser.sprites[0];
        puff.x = Mathf.Lerp(lastPos.x, pos.x, timeStacker) - camPos.x;
        puff.y = Mathf.Lerp(lastPos.y, pos.y, timeStacker) - camPos.y;
        puff.scale = Mathf.Lerp(0.8f, 2.6f, now);
        puff.alpha = 0.55f * Mathf.InverseLerp(0f, 0.08f, now) * (1f - now);
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) => sLeaser.sprites[0].color = Color.white;
}

/// <summary>A clump of thrown snow.</summary>
internal sealed class Powder : CosmeticSprite
{
    private readonly float size = Random.Range(0.12f, 0.4f);
    private float life = 1f;
    private float lastLife = 1f;

    public Powder(Vector2 pos, Vector2 vel)
    {
        this.pos = lastPos = pos;
        this.vel = vel;
    }

    /// <summary>The colour of lying snow in this room.</summary>
    public static Color Snow(RoomPalette palette) => Color.Lerp(new Color(0.8f, 0.83f, 0.87f), palette.blackColor, 0.15f + palette.darkness * 0.45f);

    public override void Update(bool eu)
    {
        base.Update(eu);
        vel.y -= 0.5f;
        vel *= 0.95f;
        lastLife = life;
        life -= 0.035f;
        if (life <= 0f || room.GetTile(pos).Solid) Destroy();
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new[] { new FSprite("Circle20") { scale = size } };
        AddToContainer(sLeaser, rCam, rCam.ReturnFContainer("Items"));
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        sLeaser.sprites[0].x = Mathf.Lerp(lastPos.x, pos.x, timeStacker) - camPos.x;
        sLeaser.sprites[0].y = Mathf.Lerp(lastPos.y, pos.y, timeStacker) - camPos.y;
        sLeaser.sprites[0].scale = size * Mathf.Sqrt(Mathf.Max(0f, Mathf.Lerp(lastLife, life, timeStacker)));
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) => sLeaser.sprites[0].color = Snow(palette);
}
