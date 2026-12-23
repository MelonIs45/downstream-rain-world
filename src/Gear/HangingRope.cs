using System;
using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>
/// A rope fixed at the top and hanging free below. Slugcats climb it the same way they climb the game's vines.
/// Overgrown ropes are the Forebear's, centuries on: heavier, stiffer and covered in leaves.
/// </summary>
internal sealed class HangingRope : UpdatableAndDeletable, IClimbableVine, IDrawable
{
    private const float LinkLength = 20f;

    private static readonly Color FreshColor = new(0.78f, 0.66f, 0.42f);
    private static readonly Color VineColor = new(0.24f, 0.34f, 0.16f);
    private static readonly Color LeafColor = new(0.36f, 0.50f, 0.20f);

    private readonly Vector2 top;
    private readonly bool overgrown;
    private readonly Vector2[] pos;
    private readonly Vector2[] lastPos;
    private readonly Vector2[] vel;
    private readonly float[] leafSide;

    /// <param name="length">In tiles. One link covers one tile.</param>
    public HangingRope(Room room, Vector2 top, int length, bool overgrown)
    {
        this.room = room;
        this.top = top;
        this.overgrown = overgrown;

        int links = Math.Max(2, length) + 1;
        pos = new Vector2[links];
        lastPos = new Vector2[links];
        vel = new Vector2[links];
        for (int i = 0; i < links; i++) pos[i] = lastPos[i] = top + new Vector2(0f, -LinkLength * i);

        // Always the same leaves for the same rope.
        leafSide = new float[overgrown ? links : 0];
        var random = new System.Random((int)top.x * 31 + (int)top.y);
        for (int i = 0; i < leafSide.Length; i++) leafSide[i] = (float)(random.NextDouble() * 2 - 1);

        if (room.climbableVines == null)
        {
            room.climbableVines = new ClimbableVinesSystem();
            room.AddObject(room.climbableVines);
        }
        room.climbableVines.vines.Add(this);
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        float drag = overgrown ? 0.93f : 0.97f;
        for (int i = 1; i < pos.Length; i++)
        {
            lastPos[i] = pos[i];
            vel[i].y -= 0.9f * room.gravity;
            pos[i] += vel[i];
        }

        // Pull each link back to its length, from both ends so a hanging slugcat doesn't stretch it.
        for (int pass = 0; pass < 10; pass++)
        {
            for (int i = 1; i < pos.Length; i++) Tighten(i);
            for (int i = pos.Length - 1; i > 0; i--) Tighten(i);
        }

        for (int i = 1; i < pos.Length; i++)
        {
            // Rest against walls instead of passing through them.
            if (room.GetTile(pos[i]).Solid && !room.GetTile(lastPos[i]).Solid) pos[i] = lastPos[i];

            // Speed is however far it really moved, which keeps long ropes from shaking.
            vel[i] = Vector2.ClampMagnitude(pos[i] - lastPos[i], 20f) * drag;
        }
    }

    private void Tighten(int i)
    {
        Vector2 between = pos[i] - pos[i - 1];
        float distance = between.magnitude;
        if (distance <= LinkLength || distance < 0.01f) return;

        Vector2 pull = between / distance * (distance - LinkLength);
        if (i == 1)
        {
            pos[i] -= pull;
            return;
        }
        pos[i] -= pull * 0.5f;
        pos[i - 1] += pull * 0.5f;
    }

    public override void Destroy()
    {
        room?.climbableVines?.vines.Remove(this);
        base.Destroy();
    }

    int IClimbableVine.TotalPositions() => pos.Length;
    Vector2 IClimbableVine.Pos(int index) => pos[index];
    float IClimbableVine.Rad(int index) => 2f;

    // Heavy enough that climbing feels steady, light enough to swing on.
    float IClimbableVine.Mass(int index) => overgrown ? 0.6f : 0.35f;

    void IClimbableVine.Push(int index, Vector2 movement)
    {
        if (index == 0) return;
        pos[index] += movement;
        vel[index] += movement;
    }

    void IClimbableVine.BeingClimbedOn(Creature crit) { }
    bool IClimbableVine.CurrentlyClimbable() => !slatedForDeletetion;

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        // The rope, the hook at the top, then any leaves.
        sLeaser.sprites = new FSprite[2 + leafSide.Length];
        sLeaser.sprites[0] = TriangleMesh.MakeLongMesh(pos.Length - 1, false, false);
        sLeaser.sprites[1] = new FSprite("Circle20") { scale = 0.45f };
        for (int i = 0; i < leafSide.Length; i++)
        {
            sLeaser.sprites[2 + i] = new FSprite("LizardScaleA3")
            {
                anchorY = 0f,
                scaleX = 0.7f * Mathf.Sign(leafSide[i]),
                scaleY = 0.45f + 0.3f * Mathf.Abs(leafSide[i]),
            };
        }
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        var mesh = (TriangleMesh)sLeaser.sprites[0];
        float width = overgrown ? 2.2f : 1.2f;
        Vector2 previous = top;
        for (int i = 1; i < pos.Length; i++)
        {
            Vector2 next = Vector2.Lerp(lastPos[i], pos[i], timeStacker);
            Vector2 side = Custom.PerpendicularVector((next - previous).normalized) * width;
            int v = (i - 1) * 4;
            mesh.MoveVertice(v, previous - side - camPos);
            mesh.MoveVertice(v + 1, previous + side - camPos);
            mesh.MoveVertice(v + 2, next - side - camPos);
            mesh.MoveVertice(v + 3, next + side - camPos);
            previous = next;
        }

        sLeaser.sprites[1].x = top.x - camPos.x;
        sLeaser.sprites[1].y = top.y - camPos.y;
        for (int i = 0; i < leafSide.Length; i++)
        {
            Vector2 at = Vector2.Lerp(lastPos[i], pos[i], timeStacker) - camPos;
            FSprite leaf = sLeaser.sprites[2 + i];
            leaf.x = at.x;
            leaf.y = at.y;
            leaf.rotation = Mathf.Sign(leafSide[i]) * (100f + 50f * Mathf.Abs(leafSide[i]));
        }
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        float strength = Mathf.Lerp(0.85f, 0.35f, palette.darkness);
        Color rope = Color.Lerp(palette.blackColor, overgrown ? VineColor : FreshColor, strength);
        sLeaser.sprites[0].color = rope;
        sLeaser.sprites[1].color = Color.Lerp(rope, palette.blackColor, 0.5f);
        for (int i = 2; i < sLeaser.sprites.Length; i++)
            sLeaser.sprites[i].color = Color.Lerp(palette.blackColor, LeafColor, strength);
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
    {
        newContatiner ??= rCam.ReturnFContainer("Items");
        foreach (FSprite sprite in sLeaser.sprites)
        {
            sprite.RemoveFromContainer();
            newContatiner.AddChild(sprite);
        }
    }
}
