using System;
using Microsoft.Xna.Framework;

namespace SideScroller.Src.Physics;

/// <summary>
/// Axis-Aligned Bounding Box used for all collision detection.
/// </summary>
public readonly struct AABB
{
    public readonly Vector2 Position; // top-left corner
    public readonly Vector2 Size;

    public float Left   => Position.X;
    public float Right  => Position.X + Size.X;
    public float Top    => Position.Y;
    public float Bottom => Position.Y + Size.Y;
    public Vector2 Center => Position + Size * 0.5f;

    public AABB(Vector2 position, Vector2 size)
    {
        Position = position;
        Size     = size;
    }

    public AABB(float x, float y, float w, float h)
        : this(new Vector2(x, y), new Vector2(w, h)) { }

    public bool Intersects(AABB other)
        => Left < other.Right  && Right  > other.Left
        && Top  < other.Bottom && Bottom > other.Top;

    public bool Contains(Vector2 point)
        => point.X >= Left && point.X <= Right
        && point.Y >= Top  && point.Y <= Bottom;

    /// <summary>Returns the minimum translation vector to separate two overlapping AABBs.</summary>
    public Vector2 GetOverlap(AABB other)
    {
        float ox = MathF.Min(Right,  other.Right)  - MathF.Max(Left, other.Left);
        float oy = MathF.Min(Bottom, other.Bottom) - MathF.Max(Top,  other.Top);
        return new Vector2(ox, oy);
    }

    public AABB Offset(Vector2 delta)
        => new AABB(Position + delta, Size);

    public AABB WithPosition(Vector2 pos)
        => new AABB(pos, Size);

    public Rectangle ToRectangle()
        => new Rectangle((int)Position.X, (int)Position.Y, (int)Size.X, (int)Size.Y);
}
