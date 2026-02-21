using System;
using Microsoft.Xna.Framework;
using SideScroller.Core;

namespace SideScroller.Src.Camera;

/// <summary>
/// Smooth follow camera with dead zone, look-ahead, and world bounds clamping.
/// </summary>
public class FollowCamera
{
    private Vector2 _position;
    private readonly int _viewWidth;
    private readonly int _viewHeight;
    private readonly Rectangle _worldBounds;

    private float _lookAheadX;

    public Vector2 Position => _position;

    public FollowCamera(int viewWidth, int viewHeight, Rectangle worldBounds)
    {
        _viewWidth   = viewWidth;
        _viewHeight  = viewHeight;
        _worldBounds = worldBounds;
    }

    /// <summary>
    /// Smoothly move the camera toward the target, with dead zone and look-ahead.
    /// Call once per frame after the player has moved.
    /// </summary>
    public void Follow(Vector2 target, float dt)
    {
        // Smooth look-ahead based on horizontal velocity direction
        float targetLookAhead = target.X > _position.X + _viewWidth * 0.5f
            ?  Constants.CameraLookAhead
            : -Constants.CameraLookAhead;

        _lookAheadX = MathHelper.Lerp(_lookAheadX, targetLookAhead, dt * 4f);

        // Desired camera top-left so target is centered + look-ahead
        float desiredX = target.X - _viewWidth  * 0.5f + _lookAheadX;
        float desiredY = target.Y - _viewHeight * 0.5f;

        // Dead zone: only move camera if target exits the dead zone
        float dx = desiredX - _position.X;
        float dy = desiredY - _position.Y;

        if (MathF.Abs(dx) > Constants.CameraDeadZoneX)
            desiredX = _position.X + dx - MathF.Sign(dx) * Constants.CameraDeadZoneX;
        else
            desiredX = _position.X;

        if (MathF.Abs(dy) > Constants.CameraDeadZoneY)
            desiredY = _position.Y + dy - MathF.Sign(dy) * Constants.CameraDeadZoneY;
        else
            desiredY = _position.Y;

        // Lerp toward desired
        _position.X = MathHelper.Lerp(_position.X, desiredX, Constants.CameraLerpSpeed * dt);
        _position.Y = MathHelper.Lerp(_position.Y, desiredY, Constants.CameraLerpSpeed * dt);

        // Clamp to world bounds
        _position.X = MathHelper.Clamp(_position.X, _worldBounds.Left, _worldBounds.Right  - _viewWidth);
        _position.Y = MathHelper.Clamp(_position.Y, _worldBounds.Top,  _worldBounds.Bottom - _viewHeight);
    }

    /// <summary>Returns the transform matrix to pass to SpriteBatch.Begin.</summary>
    public Matrix GetTransformMatrix()
        => Matrix.CreateTranslation(-_position.X, -_position.Y, 0f);

    /// <summary>Snap the camera to the target instantly (e.g. on level load).</summary>
    public void Snap(Vector2 target)
    {
        _position.X = MathHelper.Clamp(
            target.X - _viewWidth  * 0.5f,
            _worldBounds.Left, _worldBounds.Right  - _viewWidth);
        _position.Y = MathHelper.Clamp(
            target.Y - _viewHeight * 0.5f,
            _worldBounds.Top,  _worldBounds.Bottom - _viewHeight);
    }
}
