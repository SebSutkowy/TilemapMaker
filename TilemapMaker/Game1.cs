using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;

namespace TilemapMaker
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _graphics.PreferredBackBufferWidth = 1000;
            _graphics.PreferredBackBufferHeight = 1000;
            _graphics.IsFullScreen = false;
            _graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            Tilemap.ImportTexture(TileType.Floor, Content.Load<Texture2D>("FloorTile"));
            Tilemap.ImportTexture(TileType.Wall, Content.Load<Texture2D>("WallTile"));
            Tilemap.ImportTexture(TileType.Trap, Content.Load<Texture2D>("TrapTile"));
            Tilemap.ImportTexture(TileType.Chest, Content.Load<Texture2D>("ChestTile"));

            

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            TilemapEditor.Update();
            Debug.WriteLine(Camera.Distance);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here
            Camera.ToDraw += () => Tilemap.Draw();
            Camera.ToDraw += () => TilemapEditor.Draw();

            Camera.Display(_spriteBatch);

            base.Draw(gameTime);
        }
    }
}
