using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SideScroller.Core;
using SideScroller.Src.Input;
using SideScroller.Src.Player;
using SideScroller.Src.Camera;
using SideScroller.Src.World;

namespace SideScroller.Src.Screens;

/// <summary>
/// Main gameplay screen. Owns the world, player, and camera.
/// </summary>
public class GameplayScreen : GameScreen
{
    private SpriteBatch _spriteBatch = null!;
    private InputHandler _input = null!;
    private Level _level = null!;
    private PlayerEntity _player = null!;
    private FollowCamera _camera = null!;

    public GameplayScreen(ScreenManager screenManager) : base(screenManager) { }

    public override void LoadContent()
    {
        var game = GameRoot.Instance;
        _spriteBatch = new SpriteBatch(game.GraphicsDevice);
        _input  = new InputHandler();
        _level  = new Level(game.Content);
        _player = new PlayerEntity(_input, _level);
        _camera = new FollowCamera(
            Constants.VirtualWidth,
            Constants.VirtualHeight,
            _level.Bounds);

        _level.Load("Levels/level_01");
        _player.LoadContent(game.Content);
        _player.Spawn(_level.PlayerSpawn);
        _camera.Snap(_level.PlayerSpawn);
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _input.Update();
        _player.Update(dt);
        _camera.Follow(_player.Position, dt);
    }

    public override void Draw(GameTime gameTime)
    {
        var transform = _camera.GetTransformMatrix();

        // World-space draw (tiles, entities)
        _spriteBatch.Begin(
            sortMode: SpriteSortMode.Deferred,
            blendState: BlendState.AlphaBlend,
            samplerState: SamplerState.PointClamp,
            transformMatrix: transform);

        _level.Draw(_spriteBatch);
        _player.Draw(_spriteBatch);

        _spriteBatch.End();

        // HUD draw (no camera transform)
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        DrawHUD(_spriteBatch);
        _spriteBatch.End();
    }

    private void DrawHUD(SpriteBatch sb)
    {
        // TODO: draw health, stamina, etc.
    }
}
