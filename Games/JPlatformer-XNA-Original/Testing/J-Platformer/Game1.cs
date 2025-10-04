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
using System.IO;

namespace J_Platformer
{
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        Texture2D Wall;
        SpriteFont Debug;
        Player Player;

        KeyboardState Key;
        KeyboardState PrevKey;

        List<Tile> Tiles = new List<Tile>();
        Tile[] Info = new Tile[5];
        SoundEffectInstance BGMuse;

        public const int TILE_SIZE = 32;
        int Count = 0;
        int Score;

        bool Active = true;
        bool Last_Map = false;
        bool Render = true;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            this.IsMouseVisible = true;

            SoundEffect Music = Content.Load<SoundEffect>("BGMusic");
            SoundEffectInstance Instance = Music.CreateInstance();
            Instance.IsLooped = true;
            Instance.Volume = 1f;
            BGMuse = Instance;
        }

        protected override void Initialize()
        {

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            Wall = Content.Load<Texture2D>("Wall");
            Debug = Content.Load<SpriteFont>("Debug");

            Info[0] = new Tile(Wall, Vector2.Zero, Color.Black, 0, true);
            Info[1] = new Tile(Wall, Vector2.Zero, Color.Red, 1, true);
            Info[2] = new Tile(Wall, Vector2.Zero, Color.Blue, 2, true);
            Info[3] = new Tile(Content.Load<Texture2D>("Spike"), Vector2.Zero, Color.Black, 3, true);
            Info[4] = new Tile(Content.Load<Texture2D>("Gem"), Vector2.Zero, Color.Gold, 4, false);

            Key = Keyboard.GetState();

            Player = new Player(Content.Load<Texture2D>("Player"), Vector2.Zero, Color.White, 0);
            Player.hitSpike += Player_hitSpike;

            BGMuse.Play();
        }
        protected override void UnloadContent()
        {
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                this.Exit();

            PrevKey = Key;
            Key = Keyboard.GetState();

            if (!Last_Map)
                Active = true;

            if (Active && this.IsActive)
            {
                if (Player.hasStopped && !Last_Map)
                    GetLevel(true);

                Player.Update(gameTime, Tiles, GraphicsDevice, Last_Map);

                if (Keyboard.GetState().IsKeyDown(Keys.R) && PrevKey.IsKeyUp(Keys.R))
                    GetLevel(false);

                if (Keyboard.GetState().IsKeyDown(Keys.S) && PrevKey.IsKeyUp(Keys.S) && BGMuse.State == SoundState.Playing)
                    BGMuse.Pause();
                else if (Keyboard.GetState().IsKeyDown(Keys.S) && PrevKey.IsKeyUp(Keys.S))
                    BGMuse.Play();

                if (Keyboard.GetState().IsKeyDown(Keys.P) && PrevKey.IsKeyUp(Keys.P) && Render)
                {
                    setRender(false);
                    Render = false;
                }
                else if (Keyboard.GetState().IsKeyDown(Keys.P) && PrevKey.IsKeyUp(Keys.P))
                {
                    setRender(true);
                    Render = true;
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);
            spriteBatch.Begin();

            DrawTiles();

            if (Last_Map)
                spriteBatch.DrawString(Debug, "WELL DONE GOOD SIR! You have WON!", new Vector2(200, 200), Color.Purple);

            spriteBatch.DrawString(Debug, "Score: " + Player.Score, new Vector2(30, 30), Color.DarkOrange);

            spriteBatch.End();
            base.Draw(gameTime);
        }

        private void DrawTiles()
        {
            foreach (Tile T in Tiles)
                if (T.ID != 1 && T.shouldRender)
                    spriteBatch.Draw(T.Texture, T.Position, T.Color);

            if (Player.shouldRender)
                spriteBatch.Draw(Player.Texture, Player.Position, Player.Color);
        }

        private void GetLevel(bool Increment)
        {
            if (!Player.hasStopped && Increment)
                return;

            if (!Increment)
                Player.Score = Score;
            else
                Score = Player.Score;

            Tiles.Clear();

            if(Increment)
                Count++;

            String[] Stuff = null;
            Tile toDelete = null;
            FileInfo toUse = null;

            DirectoryInfo FInfo = new DirectoryInfo(@"Levels");

            foreach (FileInfo f in FInfo.GetFiles().OrderBy(fi => fi.Name))
                if (f.Name.Contains("Level_" + Count.ToString()))
                {
                    toUse = f;
                    break;
                }

            if (toUse == null)
            {
                Last_Map = true;
                return;
            }

            Stuff = File.ReadAllLines("Levels//" + toUse.Name);

            foreach (String s in Stuff)
            {
                String[] Data = s.Split(' ');

                Tiles.Add(new Tile(Info[Convert.ToInt32(Data[0])].Texture, new Vector2(Convert.ToInt32(Data[1]) * TILE_SIZE, Convert.ToInt32(Data[2]) * TILE_SIZE), Info[Convert.ToInt32(Data[0])].Color, Info[Convert.ToInt32(Data[0])].ID, Info[Convert.ToInt32(Data[0])].isSolid));
            }

            foreach(Tile T in Tiles)
                if (T.ID == 1)
                {
                    Player.shouldRender = true;
                    Player.Position = new Vector2(T.Position.X + 6, T.Position.Y);
                    toDelete = T;
                }

            if (toDelete != null)
                Tiles.Remove(toDelete);

            Player.hasStopped = false;
            setRender(Render);
        }

        private void setRender(bool Render)
        {
            foreach (Tile T in Tiles)
                T.shouldRender = Render;
        }

        void Player_hitSpike(object sender, EventArgs e)
        {
            GetLevel(false);
        }
    }
}
