using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace Dan_Test
{
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        public SpriteFont Font;
        public SpriteFont Cell;

        public Texture2D Box;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";

            this.IsMouseVisible = true;

            graphics.PreferredBackBufferWidth = 32 * 16;
            graphics.PreferredBackBufferHeight = 32 * 16;
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            this.Box = Content.Load<Texture2D>("Box");
            this.Font = Content.Load<SpriteFont>("SpriteFont1");
            this.Cell = Content.Load<SpriteFont>("SpriteFont2");

            base.Initialize();
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            // Allows the game to exit
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
                this.Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            spriteBatch.Begin();

            Vector2 MousePos = new Vector2(Mouse.GetState().X, Mouse.GetState().Y);

            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    Vector2 SpritePos = new Vector2(32 * x, 32 * y);

                    if (
                        MousePos.X >= SpritePos.X && MousePos.X <= SpritePos.X + 32 &&
                        MousePos.Y >= SpritePos.Y && MousePos.Y <= SpritePos.Y + 32
                        )
                    {
                        spriteBatch.Draw(this.Box, new Rectangle((int)SpritePos.X, (int)SpritePos.Y, 32, 32), Color.Red);
                    }
                    else
                    {
                        spriteBatch.Draw(this.Box, new Rectangle((int)SpritePos.X, (int)SpritePos.Y, 32, 32), Color.White);
                    }

                    spriteBatch.DrawString(this.Cell, Convert.ToString(x) + ", " + Convert.ToString(y), new Vector2(SpritePos.X + 2, SpritePos.Y + 8), Color.Black);
                }
            }

            spriteBatch.DrawString(this.Font, "X: " + Convert.ToString(MousePos.X), new Vector2(0, 0), Color.White);
            spriteBatch.DrawString(this.Font, "Y: " + Convert.ToString(MousePos.Y), new Vector2(0, 16), Color.White);
            spriteBatch.DrawString(this.Font, "X / TileSize (32): " + Convert.ToString(Math.Floor(MousePos.X / 32)), new Vector2(0, 32), Color.White);
            spriteBatch.DrawString(this.Font, "Y / TileSize (32): " + Convert.ToString(Math.Floor(MousePos.Y / 32)), new Vector2(0, 0x30), Color.White);

            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
