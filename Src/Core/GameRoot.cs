using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SideScroller.Src.Screens;

namespace SideScroller.Core;

/// <summary>
/// Entry point for the game loop. Manages the screen stack and
/// the virtual-resolution render target for consistent scaling.
/// </summary>
public class GameRoot : Game
{
    public static GameRoot Instance { get; private set; } = null!;

    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;

    private RenderTarget2D _renderTarget = null!;
    private Rectangle _destRect;

    private ScreenManager _screenManager = null!;

    public GameRoot()
    {
        Instance = this;
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth  = Constants.VirtualWidth,
            PreferredBackBufferHeight = Constants.VirtualHeight,
            IsFullScreen              = false,
            SynchronizeWithVerticalRetrace = true
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        IsFixedTimeStep = true;
        TargetElapsedTime = System.TimeSpan.FromSeconds(1.0 / 60.0);
    }

    protected override void Initialize()
    {
        _renderTarget = new RenderTarget2D(
            GraphicsDevice,
            Constants.VirtualWidth,
            Constants.VirtualHeight);

        RecalculateDestRect();
        Window.ClientSizeChanged += (_, _) => RecalculateDestRect();

        _screenManager = new ScreenManager(this);
        Components.Add(_screenManager);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screenManager.Push(new GameplayScreen(_screenManager));
    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // Draw everything to the virtual render target
        GraphicsDevice.SetRenderTarget(_renderTarget);
        GraphicsDevice.Clear(Color.Black);
        base.Draw(gameTime);

        // Scale the render target to the back buffer
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_renderTarget, _destRect, Color.White);
        _spriteBatch.End();
    }

    private void RecalculateDestRect()
    {
        int w = GraphicsDevice.PresentationParameters.BackBufferWidth;
        int h = GraphicsDevice.PresentationParameters.BackBufferHeight;
        float scale = System.Math.Min(
            (float)w / Constants.VirtualWidth,
            (float)h / Constants.VirtualHeight);
        int dw = (int)(Constants.VirtualWidth  * scale);
        int dh = (int)(Constants.VirtualHeight * scale);
        _destRect = new Rectangle((w - dw) / 2, (h - dh) / 2, dw, dh);
    }
}
