#define Debug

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
    public class Main : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        Texture2D Wall;
        Texture2D KeyT;
        Texture2D Door;
        Texture2D Gem;
        SpriteFont Debug;
        SpriteFont Large;
        SpriteFont Test;

        Texture2D ProjectileUp;
        Texture2D ProjectileRight;
        Texture2D ProjectileDown;
        Texture2D ProjectileLeft;

        Texture2D ShooterUp;
        Texture2D ShooterRight;
        Texture2D ShooterDown;
        Texture2D ShooterLeft;

        Texture2D Background;

        KeyboardState Key;
        KeyboardState PrevKey;

        List<Tile> Tiles = new List<Tile>();
        Tile[] Info;
        SoundEffectInstance BGMuse;
        TimeSpan elapsedTime = TimeSpan.Zero;

        SoundEffectInstance Gem_Pickup;

        String Level_Name = "";
        String Old_Name;

        public Player Player;
        public List<Projectile> Projectiles = new List<Projectile>();

        public const String VERSION = "Alpha 1.0";

        public const int TILE_SIZE = 32;
        int Count = 0;
        int Score;
        int FrameRate = 0;
        int FrameCounter = 0;
        
        int PlayerX = 0;
        int PlayerY = 0;
        bool PlayerOnGround = false;
        bool PlayerWalkRight = false;
        bool PlayerWalkLeft = false;
        bool PlayerCanJump = false;

        bool Active = true;
        bool Last_Map = false;
        bool Render = true;

        bool UpdateMap = true;
        bool Changed = false;

        bool TitleScreen = true;

        public Main()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            this.IsMouseVisible = true;

            SoundEffect Music = Content.Load<SoundEffect>("BGMusic");

            SoundEffectInstance Instance = Music.CreateInstance();

            Instance.IsLooped = true;
            BGMuse = Instance;

            graphics.PreferredBackBufferWidth = 1248;
            graphics.PreferredBackBufferHeight = 800;
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            //Other
            Wall = Content.Load<Texture2D>("Wall");
            KeyT = Load("Key");
            Door = Load("Door");
            Gem = Load("Gem");
            Background = Load("Background");
            Debug = Content.Load<SpriteFont>("Debug");
            Large = Content.Load<SpriteFont>("Large");
            Test = Content.Load<SpriteFont>("Test");

            //Projectiles
            ProjectileUp = Load("Multi//ProjectileUp");
            ProjectileRight = Load("Multi//ProjectileRight");
            ProjectileDown = Load("Multi//ProjectileDown");
            ProjectileLeft = Load("Multi//ProjectileLeft");

            //Shooters
            ShooterUp = Load("Multi//ShooterUp");
            ShooterRight = Load("Multi//ShooterRight");
            ShooterDown = Load("Multi//ShooterDown");
            ShooterLeft = Load("Multi//ShooterLeft");

            //Sounds
            Gem_Pickup = Content.Load<SoundEffect>("Sounds//Pickup").CreateInstance();

            Info = new Tile[22];

            Info[0] = new Tile(Wall, Vector2.Zero, Color.Black, 0, true, TileType.Block);
            Info[1] = new Tile(Wall, Vector2.Zero, Color.Red, 1, true, TileType.Block);
            Info[2] = new Tile(Wall, Vector2.Zero, Color.Blue, 2, true, TileType.Block);
            Info[3] = new Tile(Load("Spike"), Vector2.Zero, Color.Black, 3, true, TileType.Killable);
            Info[4] = new Tile(Gem, Vector2.Zero, Color.Gold, 4, false, TileType.PickupGem) { GemScore = 1 };
            Info[5] = new Tile(Door, Vector2.Zero, Color.Gold, 5, true, TileType.Door) { DoorKeyID = 1 };
            Info[6] = new Tile(KeyT, Vector2.Zero, Color.Gold, 6, false, TileType.Key) { DoorKeyID = 1 };
            Info[7] = new Tile(Gem, Vector2.Zero, Color.Cyan, 7, false, TileType.PickupGem) { GemScore = 5 };
            Info[8] = new Tile(KeyT, Vector2.Zero, Color.Cyan, 8, false, TileType.Key) { DoorKeyID = 2 };
            Info[9] = new Tile(Door, Vector2.Zero, Color.Cyan, 9, true, TileType.Door) { DoorKeyID = 2 };
            Info[10] = new Tile(Gem, Vector2.Zero, Color.Crimson, 10, false, TileType.PickupGem) { GemScore = 10 };
            Info[11] = new Tile(Door, Vector2.Zero, Color.Red, 11, true, TileType.Door) { DoorKeyID = 3 };
            Info[12] = new Tile(KeyT, Vector2.Zero, Color.Red, 12, false, TileType.Key) { DoorKeyID = 3 };
            Info[13] = new Tile(Gem, Vector2.Zero, Color.Indigo, 13, false, TileType.PickupGem) { GemScore = 50 };
            Info[14] = new Tile(ShooterUp, Vector2.Zero, Color.DarkSlateGray, 14, true, TileType.Shooter) { ProjDirection = Direction.Up };
            Info[15] = new Tile(ShooterRight, Vector2.Zero, Color.DarkSlateGray, 15, true, TileType.Shooter) { ProjDirection = Direction.Right };
            Info[16] = new Tile(ShooterDown, Vector2.Zero, Color.DarkSlateGray, 16, true, TileType.Shooter) { ProjDirection = Direction.Down };
            Info[17] = new Tile(ShooterLeft, Vector2.Zero, Color.DarkSlateGray, 17, true, TileType.Shooter) { ProjDirection = Direction.Left };
            Info[18] = new Tile(Wall, Vector2.Zero, Color.DarkMagenta, 18, false, TileType.Checkpoint);
            Info[19] = new Tile(Load("Powerups//FeatherFall"), Vector2.Zero, Color.White, 19, false, TileType.PickupPowerup) { Power = Powerups.FeatherFall };
            Info[20] = new Tile(Load("Powerups//Jump"), Vector2.Zero, Color.White, 20, false, TileType.PickupPowerup) { Power = Powerups.High_Jump };
            Info[21] = new Tile(Load("Switch"), Vector2.Zero, Color.DarkBlue, 21, false, TileType.Toggleable);

            /*Gems
             * 
             * 4 = 1 Point - Gold
             * 7 = 5 Points - Cyan
             * 10 = 10 Points - Crimson
             * 13 = 50 Points - Indigo
             * 
             * */

            /*Keys
             *
             * 6 - ID 1 - Gold
             * 8 - ID 2 - Cyan
             * 12 - ID 3 - Red
             * 
             * */

            /*Doors
             * 
             * 5 - ID 1 - Gold
             * 9 - ID 2 - Cyan
             * 11 - ID 3 - Red
             * 
             * */

            /*Turrets
             * 
             * 14 - DarkSlateGray - Upwards
             * 15 - DarkSlateGray - Right
             * 16 - DarkSlateGray - Down
             * 17 - DarkSlateGray - Left
             * 
             * */

            /*Powerups
             * 
             * 19 - FeatherFall - Gravity = 2f;
             * 20 - High Jump - _Timer = 800;
             * 
             * */

            /*Other
             * 
             * 0 - Wall - Black
             * 1 - Spawn - Red
             * 2 - Exit - Blue
             * 3 - Checkpoint - DarkMagenta
             * 
             * */

            Key = Keyboard.GetState();

            Player = new Player(Content.Load<Texture2D>("Player"), Vector2.Zero, Color.White, 0);
            Player.hitSpike += Player_hitSpike;
            Player.openDoor += Player_openDoor;
            Player.playSound += Player_playSound;
            Player.Toggle += Player_Toggle;

            BGMuse.Play();
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                this.Exit();

            PrevKey = Key;
            Key = Keyboard.GetState();

            if (!Last_Map)
                Active = true;

            if (Keyboard.GetState().IsKeyDown(Keys.Enter) && TitleScreen)
                TitleScreen = false;

            elapsedTime += gameTime.ElapsedGameTime;

            if (elapsedTime > TimeSpan.FromSeconds(1))
            {
                elapsedTime -= TimeSpan.FromSeconds(1);
                FrameRate = FrameCounter;
                FrameCounter = 0;
            }

            if (Active && this.IsActive && !TitleScreen)
            {
                if (Player.hasStopped && !Last_Map)
                    GetLevel(true);

                if (UpdateMap)
                {
                    for (int i = 0; i < Projectiles.ToArray().Length; i++)
                        Projectiles[i].Update(gameTime, this);
                    for (int i = 0; i < Projectiles.ToArray().Length; i++)
                        if (Projectiles[i].Position.Y < 0 - Projectiles[i].Texture.Height || Projectiles[i].Position.Y > GraphicsDevice.Viewport.Height + Projectiles[i].Texture.Height || Projectiles[i].Position.X > GraphicsDevice.Viewport.Width + Projectiles[i].Texture.Width || Projectiles[i].Position.X < 0 - Projectiles[i].Texture.Width)
                            Projectiles.Remove(Projectiles[i]);
                }

                foreach (Tile T in Tiles)
                {
                    Texture2D Proj = null;

                    if (T.Type == TileType.Shooter)
                    {
                        if (T.ProjDirection == Direction.Up)
                            Proj = ProjectileUp;
                        else if (T.ProjDirection == Direction.Right)
                            Proj = ProjectileRight;
                        else if (T.ProjDirection == Direction.Down)
                            Proj = ProjectileDown;
                        else
                            Proj = ProjectileLeft;

                        if (UpdateMap)
                            T.Update(gameTime, Projectiles, ref Proj);
                    }
                    if (T.Type == TileType.Toggleable)
                        if (UpdateMap)
                            T.Update(gameTime, Projectiles, ref Proj);
                }

                Player.Update(gameTime, Tiles, GraphicsDevice, Projectiles, Last_Map, ref PlayerX, ref PlayerY, ref PlayerOnGround, ref PlayerWalkRight, ref PlayerWalkLeft, ref PlayerCanJump);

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

            #if Debug
                if (Keyboard.GetState().IsKeyDown(Keys.F1) && PrevKey.IsKeyUp(Keys.F1))
                    GetLevel(true);
            #endif
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);
            spriteBatch.Begin();

            FrameCounter++;

            DrawTiles();

            if (Last_Map)
                spriteBatch.DrawString(Large, "Congratulations, you have beaten the game", new Vector2(150, 300), Color.Purple);

        #if Debug
            spriteBatch.DrawString(Debug, "X:" + PlayerX, new Vector2(30, 70), Color.DarkGray);
            spriteBatch.DrawString(Debug, "Y:" + PlayerY, new Vector2(30, 90), Color.DarkGray);
            spriteBatch.DrawString(Debug, "CellX:" + (int)PlayerX / TILE_SIZE, new Vector2(30, 110), Color.DarkGray);
            spriteBatch.DrawString(Debug, "CellY:" + (int)PlayerY / TILE_SIZE, new Vector2(30, 130), Color.DarkGray);
            spriteBatch.DrawString(Debug, "MouseX:" + (int)Mouse.GetState().X / TILE_SIZE, new Vector2(30, 150), Color.DarkGray);
            spriteBatch.DrawString(Debug, "MouseY:" + (int)Mouse.GetState().Y / TILE_SIZE, new Vector2(30, 170), Color.DarkGray);
            spriteBatch.DrawString(Debug, "Tiles:" + Tiles.ToArray().Length, new Vector2(30, 190), Color.DarkGray);
            spriteBatch.DrawString(Debug, "Projectiles:" + Projectiles.ToArray().Length, new Vector2(30, 210), Color.DarkGray);
            spriteBatch.DrawString(Debug, "OnGround:" + PlayerOnGround, new Vector2(30, 230), Color.DarkGray);
            spriteBatch.DrawString(Debug, "WalkLeft:" + PlayerWalkLeft, new Vector2(30, 250), Color.DarkGray);
            spriteBatch.DrawString(Debug, "WalkRight:" + PlayerWalkRight, new Vector2(30, 270), Color.DarkGray);
            spriteBatch.DrawString(Debug, "CanJump:" + !PlayerCanJump, new Vector2(30, 290), Color.DarkGray);
            spriteBatch.DrawString(Debug, "Powerup:" + GetPowerName(Player.Powerup) + " " + Player.Powerup, new Vector2(30, 310), Color.DarkGray);

            spriteBatch.DrawString(Debug, "" + FrameRate, new Vector2(0, 450), Color.DarkGray);
        #endif

            #region DrawString
            if (!TitleScreen)
            {
                spriteBatch.DrawString(Debug, "Score: " + Player.Score, new Vector2(30, 30), Color.DarkGray);

                if (Count != new DirectoryInfo("Levels").GetFiles().Length)
                    spriteBatch.DrawString(Debug, "Level: " + Level_Name, new Vector2(30, 50), Color.DarkGray);
                else
                    spriteBatch.DrawString(Debug, "Level: " + Level_Name + " (Final Level)", new Vector2(30, 50), Color.DarkGray);
            }
            else
            {
                spriteBatch.Draw(Background, new Vector2((GraphicsDevice.Viewport.Width / 2) - (Background.Width / 2) + 30, -150), Color.White);
                spriteBatch.DrawString(Test, "Press ENTER to start", new Vector2((GraphicsDevice.Viewport.Width / 2) - (Test.MeasureString("Press ENTER to start").X / 2), 600), Color.Black);
                spriteBatch.DrawString(Debug, "Version: " + VERSION, new Vector2(0, 770), Color.Black);
            }
            #endregion

            spriteBatch.End();
            base.Draw(gameTime);
        }

        private void DrawTiles()
        {
            List<Tile> Shooters = new List<Tile>();

            foreach (Tile T in Tiles)
                if (T.ID != 1 && T.shouldRender && T.Type != TileType.Shooter)
                    spriteBatch.Draw(T.Texture, T.Position, T.Color);
                else if (T.Type == TileType.Shooter)
                    Shooters.Add(T);

            for (int i = 0; i < Projectiles.ToArray().Length; i++)
                if (Projectiles[i].shouldRender)
                    Projectiles[i].Draw(spriteBatch);

            foreach (Tile T in Shooters)
                spriteBatch.Draw(T.Texture, T.Position, T.Color);

            if (Player.shouldRender)
                spriteBatch.Draw(Player.Texture, Player.Position, Player.Color);
        }

        private void GetLevel(bool Increment)
        {
            #if Debug
            #else
                if (!Player.hasStopped && Increment)
                    return;
            #endif

            if (Last_Map)
                return;

            Old_Name = Level_Name;

            if (!Increment)
            {
                Player.Score = Score;
                Player.Ichi = Score + 20;
            }
            else
                Score = Player.Score;

            Tiles.Clear();
            Projectiles.Clear();

            if(Increment)
                Count++;

            Level_Name = Count.ToString();

            String[] Stuff = null;
            Tile toDelete = null;
            FileInfo toUse = null;

            DirectoryInfo FInfo = new DirectoryInfo(@"Levels");

            Player.Powerup = Powerups.None;

            foreach (FileInfo f in FInfo.GetFiles().OrderBy(fi => fi.Name))
                if (f.Name.Contains("Level_" + Count.ToString()))
                {
                    toUse = f;
                    break;
                }

            if (toUse == null)
            {
                Last_Map = true;
                Count--;
                return;
            }

            Stuff = File.ReadAllLines("Levels//" + toUse.Name);

            foreach (String s in Stuff)
            {
                String[] Data = s.Split(' ');

                if (s.StartsWith(";"))
                {
                    String[] InnerData = Data[0].Split('=');

                #if Debug
                    if (InnerData.First().Contains("Update"))
                    {
                        if (InnerData.Last().ToLower().Contains("false"))
                        {
                            UpdateMap = false;
                            Changed = true;
                        }
                    }
                #endif

                    if (InnerData.First().Contains("Name"))
                    {
                        Level_Name = InnerData.Last();
                    }

                    if (InnerData.First().Contains("DebugOnly"))
                    {
                        #if !Debug
                        GetLevel(true);
                        return;
                        #endif
                    }
                }

                if (Data.Length < 3)
                    continue;

                try
                {
                    if (Data[0].StartsWith(";"))
                    {
                    }
                    else
                    {
                        if (Info[Convert.ToInt32(Data[0])].Type != TileType.Shooter && Info[Convert.ToInt32(Data[0])].Type != TileType.Toggleable)
                            Tiles.Add(new Tile(Info[Convert.ToInt32(Data[0])].Texture ?? Info[0].Texture, new Vector2(Convert.ToInt32(Data[1]) * TILE_SIZE, Convert.ToInt32(Data[2]) * TILE_SIZE), Info[Convert.ToInt32(Data[0])].Color, Info[Convert.ToInt32(Data[0])].ID, Info[Convert.ToInt32(Data[0])].isSolid, Info[Convert.ToInt32(Data[0])].Type, Info[Convert.ToInt32(Data[0])].GemScore, Info[Convert.ToInt32(Data[0])].DoorKeyID, Info[Convert.ToInt32(Data[0])].Power));
                        else if (Info[Convert.ToInt32(Data[0])].Type == TileType.Shooter && Data.Length >= 4)
                        {
                            int Number = Convert.ToInt32(Data[0]);

                            Tiles.Add(new Tile(Info[Number].Texture ?? Info[0].Texture, new Vector2(Convert.ToInt32(Data[1]) * TILE_SIZE, Convert.ToInt32(Data[2]) * TILE_SIZE), Info[Number].Color, Number, Info[Number].isSolid, Info[Number].Type, Info[Number].GemScore, Info[Number].DoorKeyID, Info[Number].Power) { TIMER_TIME = Convert.ToInt32(Data[3]), ProjDirection = Info[Number].ProjDirection });
                        }
                        else if (Info[Convert.ToInt32(Data[0])].Type == TileType.Toggleable && Data.Length >= 5)
                        {
                            int Number = Convert.ToInt32(Data[0]);

                            Tiles.Add(new Tile(Info[Number].Texture ?? Info[0].Texture, new Vector2(Convert.ToInt32(Data[1]) * TILE_SIZE, Convert.ToInt32(Data[2]) * TILE_SIZE), Info[Number].Color, Number, Info[Number].isSolid, Info[Number].Type, Info[Number].GemScore, Info[Number].DoorKeyID, Info[Number].Power) { lever_X = Convert.ToInt32(Data[3]), lever_Y = Convert.ToInt32(Data[4]) });
                        }
                    }
                }
                catch (IndexOutOfRangeException ex)
                {
                    Data[0] = "4";
                    Tiles.Add(new Tile(Info[Convert.ToInt32(Data[0])].Texture ?? Info[0].Texture, new Vector2(Convert.ToInt32(Data[1]) * TILE_SIZE, Convert.ToInt32(Data[2]) * TILE_SIZE), Color.Black, Info[Convert.ToInt32(Data[0])].ID, Info[Convert.ToInt32(Data[0])].isSolid, Info[Convert.ToInt32(Data[0])].Type, 0, Info[Convert.ToInt32(Data[0])].DoorKeyID, Info[Convert.ToInt32(Data[0])].Power));
                }
            }

            foreach (Tile T in Tiles)
                if (T.ID == 1)
                {
                    Player.shouldRender = true;
                    Player.Position = new Vector2(T.Position.X + 6, T.Position.Y);
                    toDelete = T;
                }

            if (toDelete != null)
                Tiles.Remove(toDelete);

            if (!Changed)
                UpdateMap = true;

            if (Level_Name.Equals(Old_Name))
                Level_Name = Count.ToString();

            Changed = false;
            Player.hasStopped = false;
            Player.Checkpoint = null;
            setRender(Render);
        }

        private void setRender(bool Render)
        {
            foreach (Tile T in Tiles)
                if(T.Type != TileType.Door && T.Type != TileType.Key && T.Type != TileType.PickupGem && T.Type != TileType.PickupPowerup)
                    T.shouldRender = Render;
        }

        private String GetPowerName(int ID)
        {
            switch (ID)
            {
                case 0:
                    return "None";
                case 1:
                    return "FeatherFall";
                case 2:
                    return "High Jump";
                case 3:
                    return "Colorless";
                default:
                    return "None";
            }
        }

        private Texture2D Load(String Asset)
        {
            try
            {
                return Content.Load<Texture2D>(Asset) ?? Wall;
            }
            catch
            {
                return Wall;
            }
        }

        public void Player_hitSpike(object sender, EventArgs e)
        {
            if (Player.Checkpoint == null)
                GetLevel(false);
            else
                Player.Position = new Vector2(Player.Checkpoint.Position.X + 6, Player.Checkpoint.Position.Y + 4);
        }

        public void PlaySound(String SoundName)
        {
            SoundEffectInstance Sound = Content.Load<SoundEffect>("Sounds//" + SoundName).CreateInstance();

            Sound.Play();
        }

        void Player_openDoor(object sender, EventArgs e)
        {
            int IDKD = (int)sender;

            foreach(Tile T in Tiles)
            {
                if(T.Type == TileType.Door)
                    if (T.DoorKeyID == IDKD)
                    {
                        T.shouldRender = false;
                        T.isSolid = false;
                    }

                if (T.Type == TileType.Key)
                    if (T.DoorKeyID == IDKD)
                        T.shouldRender = false;
            }
        }

        void Player_playSound(object sender, EventArgs e)
        {
            String Sound = (String)sender;

            if (Sound == "Gem")
                PlaySound("Pickup");
        }

        void Player_Toggle(object sender, EventArgs e)
        {
            int[] Position = (int[])sender;

            int X = Position[0];
            int Y = Position[1];

            foreach(Tile T in Tiles)
                if ((int)(T.Position.X / TILE_SIZE) == X && (int)(T.Position.Y / TILE_SIZE) == Y)
                {
                    if (Position[2] == 0)
                        T.Enabled = false;
                    else
                        T.Enabled = true;
                    break;
                }
        }
    }
}
