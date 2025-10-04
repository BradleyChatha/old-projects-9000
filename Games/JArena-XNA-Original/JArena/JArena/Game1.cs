using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

using JArena.Data;
using JArena.Controls;
using JArena.Gamestates;

namespace JArena
{
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";

            if (File.Exists("Compile.txt"))
            {
                DataManager.CompileData();
            }

            IsMouseVisible = true;
            Gamestate_Manager.requestWindowChange += Gamestate_Manager_requestWindowChange;
        }

        void Gamestate_Manager_requestWindowChange(object sender, EventArgs e)
        {
            Gamestate_Manager.SetWindowSize(ref graphics);
            Gamestate_Manager.Start_State(GraphicsDevice);
        }

        protected override void Initialize()
        {
            base.Initialize();

            Gamestate_Manager.Set_State(new Main_Menu());
            Gamestate_Manager.SetWindowSize(ref graphics);
            Gamestate_Manager.Start_State(GraphicsDevice);
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            Global.Fonts["Textbox_Font1"] = Content.Load<SpriteFont>("Textbox_Font");
            Global.Fonts["Textbox_Font2"] = Content.Load<SpriteFont>("Namebox_Font");
            Global.Fonts["cn_10x"] = Content.Load<SpriteFont>("cn_10x");
            Global.Fonts["cn_12x"] = Content.Load<SpriteFont>("cn_12x");
            Global.Fonts["cn_14x"] = Content.Load<SpriteFont>("cn_14x");
        }

        protected override void UnloadContent()
        {
            Gamestate_Manager.Unload();
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                this.Exit();

            Gamestate_Manager.Update(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            spriteBatch.Begin();

            Gamestate_Manager.Draw(gameTime, spriteBatch);

            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
