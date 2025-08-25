using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace TilemapMaker
{
    public static class TilemapEditor
    {
        // Takes input, displays current tile (50% opacity), places and removes tiles from the tilemap.
        private static KeyboardState previousKeyboard;
        private static KeyboardState currentKeyboard = new KeyboardState();
        private static MouseState mouseState;

        private static TileType currentTile = (TileType)0;

        public static void Update()
        {
            previousKeyboard = currentKeyboard;
            currentKeyboard = Keyboard.GetState();
            mouseState = Mouse.GetState();

            int numOfTypes = Enum.GetNames(typeof(TileType)).Length;
            int currentTileNum = (int)currentTile;

            if (WasKeyPressed(Keys.Down))
                currentTile = (TileType)(((currentTileNum - 1) % numOfTypes + numOfTypes) % numOfTypes);
            if (WasKeyPressed(Keys.Up))
                currentTile = (TileType)(((currentTileNum + 1) % numOfTypes + numOfTypes) % numOfTypes);

            if (currentKeyboard.IsKeyDown(Keys.A))
            {
                Point direction = new Point(-5, 0);
                Camera.Move(direction);
            }
            if (currentKeyboard.IsKeyDown(Keys.D))
            {
                Point direction = new Point(5, 0);
                Camera.Move(direction);
            }
            if (currentKeyboard.IsKeyDown(Keys.W))
            {
                Point direction = new Point(0, -5);
                Camera.Move(direction);
            }
            if (currentKeyboard.IsKeyDown(Keys.S))
            {
                Point direction = new Point(0, 5);
                Camera.Move(direction);
            }

            if (currentKeyboard.IsKeyDown(Keys.LeftShift))
                Camera.Zoom(amount: 0.01f);
            if(currentKeyboard.IsKeyDown(Keys.LeftControl))
                Camera.Zoom(amount: -0.01f);

            Point position = MousePosToTilemapPos();
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                Tilemap.AddTile(position, currentTile);
            }
            if (mouseState.RightButton == ButtonState.Pressed)
            {
                Tilemap.RemoveTile(position);
            }

            if (WasKeyPressed(Keys.Q))
            {
                Tilemap.Serialize();
            }

            if (WasKeyPressed(Keys.E))
            {
                Tilemap.Deserialize();
            }
        }

        public static bool WasKeyPressed(Keys key) => !previousKeyboard.IsKeyDown(key) && currentKeyboard.IsKeyDown(key);

        public static Point MousePosToTilemapPos()
        {
            Point tilemapPos = new Point();
            int dx = mouseState.X - Camera.Offset.X;
            int dy = mouseState.Y - Camera.Offset.Y;
            int tileSize = (int) (Tilemap.TILE_SIZE / Camera.Distance);
            if (dx >= 0)
                tilemapPos.X = dx / tileSize;
            else if(dx < 0)
                tilemapPos.X = (dx - tileSize) / tileSize;
            if (dy >= 0)
                tilemapPos.Y = dy / tileSize;
            else if (dy < 0)
                tilemapPos.Y = (dy - tileSize) / tileSize;

            return tilemapPos;
        }

        public static void Draw()
        {
            Point position = MousePosToTilemapPos();
            Tile tile = new Tile
            {
                Position = position,
                Type = currentTile
            };
            Tilemap.DrawTile(tile);
        }

    }
}
