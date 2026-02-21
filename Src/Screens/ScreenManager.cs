using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SideScroller.Src.Screens;

/// <summary>
/// Stack-based screen manager. Screens on top receive input/update/draw.
/// Screens below can optionally still draw (e.g. pause overlay).
/// </summary>
public class ScreenManager : DrawableGameComponent
{
    private readonly Stack<GameScreen> _screens = new();

    public ScreenManager(Game game) : base(game) { }

    public void Push(GameScreen screen)
    {
        _screens.Push(screen);
        screen.LoadContent();
    }

    public void Pop()
    {
        if (_screens.Count > 0)
        {
            _screens.Pop().UnloadContent();
        }
    }

    public void Replace(GameScreen screen)
    {
        Pop();
        Push(screen);
    }

    public override void Update(GameTime gameTime)
    {
        if (_screens.Count == 0) return;
        _screens.Peek().Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        foreach (var screen in _screens)
        {
            if (screen.DrawBelowTop || screen == _screens.Peek())
                screen.Draw(gameTime);
        }
    }
}
