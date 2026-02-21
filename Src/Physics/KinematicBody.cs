using Microsoft.Xna.Framework;
using SideScroller.Core;
using SideScroller.Src.World;

namespace SideScroller.Src.Physics;

/// <summary>
/// Swept AABB kinematic body. Resolves collisions against the level tilemap
/// one axis at a time to avoid corner-catching artifacts.
/// </summary>
public class KinematicBody
{
    public Vector2 Position;
    public Vector2 Velocity;
    public readonly Vector2 Size;

    public bool IsGrounded    { get; private set; }
    public bool WasGrounded   { get; private set; }
    public bool IsOnWall      { get; private set; }
    public bool IsCeilingHit  { get; private set; }

    public AABB Bounds => new AABB(Position, Size);

    public KinematicBody(Vector2 position, Vector2 size)
    {
        Position = position;
        Size     = size;
    }

    /// <summary>
    /// Integrate velocity, then resolve collisions against the level.
    /// Call once per frame after applying forces/input to Velocity.
    /// </summary>
    public void Move(float dt, Level level)
    {
        WasGrounded  = IsGrounded;
        IsGrounded   = false;
        IsOnWall     = false;
        IsCeilingHit = false;

        // Apply gravity
        Velocity.Y = MathHelper.Clamp(
            Velocity.Y + Constants.Gravity * dt,
            -Constants.MaxFallSpeed,
            Constants.MaxFallSpeed);

        // Resolve X axis
        Position.X += Velocity.X * dt;
        ResolveAxis(level, horizontal: true);

        // Resolve Y axis
        Position.Y += Velocity.Y * dt;
        ResolveAxis(level, horizontal: false);
    }

    private void ResolveAxis(Level level, bool horizontal)
    {
        var bounds = Bounds;
        foreach (var tile in level.GetSolidTilesNear(bounds))
        {
            if (!bounds.Intersects(tile)) continue;

            var overlap = bounds.GetOverlap(tile);

            if (horizontal)
            {
                float push = Velocity.X > 0 ? -overlap.X : overlap.X;
                Position.X += push;
                Velocity.X  = 0f;
                IsOnWall    = true;
            }
            else
            {
                float push = Velocity.Y > 0 ? -overlap.Y : overlap.Y;
                Position.Y += push;

                if (Velocity.Y > 0)
                    IsGrounded   = true;
                else
                    IsCeilingHit = true;

                Velocity.Y = 0f;
            }

            bounds = Bounds; // refresh after push
        }
    }
}
