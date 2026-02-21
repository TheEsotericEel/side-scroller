using Microsoft.Xna.Framework;

namespace SideScroller.Src.Screens;

/// <summary>
/// Base class for all game screens (gameplay, pause, main menu, etc.)
/// </summary>
public abstract class GameScreen
{
    protected ScreenManager ScreenManager { get; }

    /// <summary>When true, this screen is drawn even when it is not on top of the stack.</summary>
    public virtual bool DrawBelowTop => false;

    protected GameScreen(ScreenManager screenManager)
    {
        ScreenManager = screenManager;
    }

    public virtual void LoadContent()   { }
    public virtual void UnloadContent() { }
    public abstract void Update(GameTime gameTime);
    public abstract void Draw(GameTime gameTime);
}
