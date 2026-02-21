namespace SideScroller.Core;

public static class Constants
{
    // Virtual resolution - all game logic runs at this resolution
    public const int VirtualWidth  = 1280;
    public const int VirtualHeight = 720;

    // Physics
    public const float Gravity          = 1800f; // px/s²
    public const float MaxFallSpeed     = 900f;  // px/s (terminal velocity)
    public const float GroundFriction   = 0.18f; // lerp factor when grounded
    public const float AirFriction      = 0.06f; // lerp factor when airborne

    // Player movement
    public const float MoveSpeed        = 280f;  // px/s
    public const float JumpForce        = -620f; // px/s (negative = up)
    public const float DashSpeed        = 560f;  // px/s
    public const float DashDuration     = 0.18f; // seconds
    public const float DashCooldown     = 0.6f;  // seconds
    public const float CoyoteTime       = 0.10f; // seconds
    public const float JumpBufferTime   = 0.12f; // seconds

    // Camera
    public const float CameraLerpSpeed  = 6f;
    public const float CameraLookAhead  = 80f;   // px ahead of player
    public const float CameraDeadZoneX  = 40f;
    public const float CameraDeadZoneY  = 30f;
}
