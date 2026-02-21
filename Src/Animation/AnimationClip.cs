using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SideScroller.Src.Animation;

/// <summary>
/// Defines a single named animation: a list of source rectangles on a texture,
/// a playback speed, and whether it loops.
/// </summary>
public class AnimationClip
{
    public Texture2D Texture  { get; }
    public List<Rectangle> Frames { get; }
    public float Fps     { get; }
    public bool  Looping { get; }

    public AnimationClip(Texture2D texture, List<Rectangle> frames, float fps, bool looping = true)
    {
        Texture = texture;
        Frames  = frames;
        Fps     = fps;
        Looping = looping;
    }

    /// <summary>
    /// Convenience factory: builds frames from a uniform grid on the texture.
    /// </summary>
    public static AnimationClip FromGrid(
        Texture2D texture,
        int frameWidth, int frameHeight,
        int startFrame, int frameCount,
        float fps, bool looping = true)
    {
        int cols = texture.Width / frameWidth;
        var frames = new List<Rectangle>(frameCount);

        for (int i = 0; i < frameCount; i++)
        {
            int idx = startFrame + i;
            int col = idx % cols;
            int row = idx / cols;
            frames.Add(new Rectangle(col * frameWidth, row * frameHeight, frameWidth, frameHeight));
        }

        return new AnimationClip(texture, frames, fps, looping);
    }
}
