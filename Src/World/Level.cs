using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SideScroller.Src.Physics;

namespace SideScroller.Src.World;

/// <summary>
/// Holds all tile data for a level. Loads from a simple CSV/text format
/// until a full Tiled (.tmx) pipeline is wired up.
/// Provides solid tile queries for the physics system.
/// </summary>
public class Level
{
    public const int TileSize = 16;

    private readonly ContentManager _content;
    private Texture2D? _tileset;

    private int[,] _solidLayer = new int[0, 0];
    private int[,] _decorLayer = new int[0, 0];

    private int _cols;
    private int _rows;

    public Rectangle Bounds => new Rectangle(0, 0, _cols * TileSize, _rows * TileSize);
    public Vector2   PlayerSpawn { get; private set; }

    public Level(ContentManager content)
    {
        _content = content;
    }

    /// <summary>Load a level by asset path (without extension).</summary>
    public void Load(string assetPath)
    {
        // TODO: Replace with Tiled .tmx loader once pipeline is set up.
        // For now, generate a hard-coded test level so the game runs.
        LoadTestLevel();
    }

    private void LoadTestLevel()
    {
        _cols = 80;
        _rows = 20;
        _solidLayer = new int[_rows, _cols];
        _decorLayer = new int[_rows, _cols];

        // Ground row
        for (int c = 0; c < _cols; c++)
            _solidLayer[_rows - 1, c] = 1;

        // Some platforms
        for (int c = 10; c < 18; c++) _solidLayer[_rows - 5, c] = 1;
        for (int c = 22; c < 30; c++) _solidLayer[_rows - 8, c] = 1;
        for (int c = 35; c < 45; c++) _solidLayer[_rows - 6, c] = 1;

        // Left/right walls
        for (int r = 0; r < _rows; r++)
        {
            _solidLayer[r, 0]        = 1;
            _solidLayer[r, _cols -1] = 1;
        }

        PlayerSpawn = new Vector2(3 * TileSize, (_rows - 3) * TileSize);
    }

    /// <summary>
    /// Returns AABBs of solid tiles that overlap or are adjacent to the given bounds.
    /// Used by KinematicBody for broad-phase collision.
    /// </summary>
    public IEnumerable<AABB> GetSolidTilesNear(AABB bounds)
    {
        int minC = System.Math.Max(0,       (int)(bounds.Left   / TileSize) - 1);
        int maxC = System.Math.Min(_cols-1, (int)(bounds.Right  / TileSize) + 1);
        int minR = System.Math.Max(0,       (int)(bounds.Top    / TileSize) - 1);
        int maxR = System.Math.Min(_rows-1, (int)(bounds.Bottom / TileSize) + 1);

        for (int r = minR; r <= maxR; r++)
        for (int c = minC; c <= maxC; c++)
        {
            if (_solidLayer[r, c] != 0)
                yield return new AABB(c * TileSize, r * TileSize, TileSize, TileSize);
        }
    }

    public void Draw(SpriteBatch sb)
    {
        if (_tileset is null) return;

        for (int r = 0; r < _rows; r++)
        for (int c = 0; c < _cols; c++)
        {
            if (_solidLayer[r, c] != 0)
            {
                sb.Draw(
                    _tileset,
                    new Rectangle(c * TileSize, r * TileSize, TileSize, TileSize),
                    new Rectangle(0, 0, TileSize, TileSize),
                    Color.White);
            }
        }
    }
}
