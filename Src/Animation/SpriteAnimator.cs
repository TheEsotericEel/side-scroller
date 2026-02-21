using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SideScroller.Src.Animation;

/// <summary>
/// Frame-based sprite sheet animator.
/// Animations are registered by name and driven by elapsed time.
/// </summary>
public class SpriteAnimator
{
    private readonly Dictionary<string, AnimationClip> _clips = new();
    private AnimationClip? _current;
    private string _currentName = string.Empty;
    private float _elapsed;
    private int _frameIndex;
    private bool _flipX;

    public string CurrentClip => _currentName;
    public bool IsFlippedX
    {
        get => _flipX;
        set => _flipX = value;
    }

    /// <summary>Register a named animation clip.</summary>
    public void AddClip(string name, AnimationClip clip)
        => _clips[name] = clip;

    /// <summary>Switch to a clip by name. No-op if already playing.</summary>
    public void Play(string name)
    {
        if (_currentName == name) return;
        if (!_clips.TryGetValue(name, out var clip)) return;

        _current     = clip;
        _currentName = name;
        _elapsed     = 0f;
        _frameIndex  = 0;
    }

    public void Update(float dt)
    {
        if (_current is null) return;

        _elapsed += dt;
        float frameDuration = 1f / _current.Fps;

        while (_elapsed >= frameDuration)
        {
            _elapsed -= frameDuration;
            _frameIndex++;

            if (_frameIndex >= _current.Frames.Count)
                _frameIndex = _current.Looping ? 0 : _current.Frames.Count - 1;
        }
    }

    /// <summary>Draw the current frame at world position.</summary>
    public void Draw(SpriteBatch sb, Vector2 position, Color tint)
    {
        if (_current is null) return;

        var frame  = _current.Frames[_frameIndex];
        var effect = _flipX ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

        sb.Draw(
            _current.Texture,
            position,
            frame,
            tint,
            rotation: 0f,
            origin: Vector2.Zero,
            scale: 1f,
            effects: effect,
            layerDepth: 0f);
    }
}
