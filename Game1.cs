using System;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GameOfLife;

public class Game1 : Game
{
    // Constants & Game Settings
    // -------------------------
    private const int GridWidth = 300;
    private const int GridHeight = 300;
    private const int TileSize = 4;

    private const int InitialAliveChancePercent = 40;

    private const int RandomSeed = 42;

    private static readonly Color AliveColor = Color.White;

    private const int framesPerStep = 10;

    // -------------------------

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Dictionary<(int x, int y), bool> _tileStatus = new Dictionary<(int x, int y), bool>();

    private Texture2D _pixelTexture; // For drawing rectangles

    Random random = new Random(RandomSeed);

    private int frameCounter = 0;
    

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        
        // Set window size based on grid
        _graphics.PreferredBackBufferWidth = GridWidth * TileSize;
        _graphics.PreferredBackBufferHeight = GridHeight * TileSize;
    }

    protected override void Initialize()
    {
        Window.Title = "Game of Life - Turn: 1";
        CreateTiles();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        
        // Create a 1x1 white pixel texture for drawing shapes
        _pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
        _pixelTexture.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || 
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (frameCounter >= framesPerStep)
        {
            var newTileStatus = UpdateTileStatus();
            _tileStatus = newTileStatus;
            frameCounter = 0;
            Window.Title = $"Game of Life - Turn: {int.Parse(Window.Title.Split(':')[1].Trim()) + 1}";
        }
        else
        {
            frameCounter++;
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();
        
        foreach (var tile in _tileStatus)
        {
            Color color = tile.Value ? AliveColor : Color.Black;
            _spriteBatch.Draw(_pixelTexture, 
                new Rectangle(tile.Key.x * TileSize, tile.Key.y * TileSize, TileSize, TileSize), 
                color);
        }
        
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void CreateTiles()
    {
        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                bool isAlive = random.Next(100) < InitialAliveChancePercent;
                _tileStatus[(x, y)] = isAlive;
            }
        }
    }

    private Dictionary<(int x, int y), bool> UpdateTileStatus()
    {
        var _futureTileStatus = new Dictionary<(int x, int y), bool>();

        foreach(var tile in _tileStatus)
        {
            var aliveNeighbors = GetNumAliveSurroundingTiles(tile.Key.x, tile.Key.y);
            if(tile.Value)
            {
                if(aliveNeighbors < 2 || aliveNeighbors > 3)
                {
                    _futureTileStatus[(tile.Key.x, tile.Key.y)] = false;
                } else
                {
                    _futureTileStatus[(tile.Key.x, tile.Key.y)] = true;
                }
            } else
            {
                if(aliveNeighbors == 3)
                {
                    _futureTileStatus[(tile.Key.x, tile.Key.y)] = true;
                } else
                {
                    _futureTileStatus[(tile.Key.x, tile.Key.y)] = false;
                }
            }
        }
        return _futureTileStatus;
    }

    private int GetNumAliveSurroundingTiles(int x, int y)
    {
        int count = 0;
        
        // 8 directions: N, NE, E, SE, S, SW, W, NW
        int[] dx = { 0, 1, 1, 1, 0, -1, -1, -1 };
        int[] dy = { -1, -1, 0, 1, 1, 1, 0, -1 };
        
        for (int i = 0; i < 8; i++)
        {
            int checkX = x + dx[i];
            int checkY = y + dy[i];
            if(checkX < 0)
            {
                checkX = GridWidth - 1;
            } else if (checkX >= GridWidth)
            {
                checkX = 0;
            }
            if(checkY < 0)
            {
                checkY = GridHeight - 1;
            } else if (checkY >= GridHeight)
            {
                checkY = 0;
            }

            if (_tileStatus.TryGetValue((checkX, checkY), out bool isAlive) && isAlive)
            {
                count++;
            }
        }
        
        return count;
    }
}
