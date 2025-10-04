using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System.IO;

using J_Platformer;

namespace Level_Editor
{
    public class Editor : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        SpriteFont Debug;

        MouseState MouseState;
        MouseState PrevMouseState;

        KeyboardState KeyState;
        KeyboardState PrevKeyState;

        List<Tile> Tiles = new List<Tile>();

        Tile[] Info;
        Tile DataTile;

        Hashtable Textures = new Hashtable();

        const int TILE_SIZE = 32;

        int X = 0;
        int Y = 0;

        public Editor()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            this.IsMouseVisible = true;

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

            Debug = Content.Load<SpriteFont>("Debug");

            Info = new Tile[22];

            Textures.Add("Door", Content.Load<Texture2D>("Door"));
            Textures.Add("Wall", Content.Load<Texture2D>("Wall"));
            Textures.Add("Gem", Content.Load<Texture2D>("Gem"));
            Textures.Add("Key", Content.Load<Texture2D>("Key"));
            Textures.Add("Spike", Content.Load<Texture2D>("Spike"));
            Textures.Add("ShooterUp", Content.Load<Texture2D>("ShooterUp"));
            Textures.Add("ShooterRight", Content.Load<Texture2D>("ShooterRight"));
            Textures.Add("ShooterDown", Content.Load<Texture2D>("ShooterDown"));
            Textures.Add("ShooterLeft", Content.Load<Texture2D>("ShooterLeft"));

            Info[0] = new Tile(Load("Wall"), Vector2.Zero, Color.Black, 0, TileType.Block);
            Info[1] = new Tile(Load("Wall"), Vector2.Zero, Color.Red, 1, TileType.Block);
            Info[2] = new Tile(Load("Wall"), Vector2.Zero, Color.Blue, 2, TileType.Block);
            Info[3] = new Tile(Load("Spike"), Vector2.Zero, Color.Black, 3, TileType.Killable);
            Info[4] = new Tile(Load("Gem"), Vector2.Zero, Color.Gold, 4, TileType.PickupGem);
            Info[5] = new Tile(Load("Door"), Vector2.Zero, Color.Gold, 5, TileType.Door);
            Info[6] = new Tile(Load("Key"), Vector2.Zero, Color.Gold, 6, TileType.Killable);
            Info[7] = new Tile(Load("Gem"), Vector2.Zero, Color.Cyan, 7, TileType.PickupGem);
            Info[8] = new Tile(Load("Key"), Vector2.Zero, Color.Cyan, 8, TileType.Key);
            Info[9] = new Tile(Load("Door"), Vector2.Zero, Color.Cyan, 9, TileType.Door);
            Info[10] = new Tile(Load("Gem"), Vector2.Zero, Color.Crimson, 10, TileType.PickupGem);
            Info[11] = new Tile(Load("Door"), Vector2.Zero, Color.Red, 11, TileType.Door);
            Info[12] = new Tile(Load("Key"), Vector2.Zero, Color.Red, 12, TileType.Key);
            Info[13] = new Tile(Load("Gem"), Vector2.Zero, Color.Indigo, 13, TileType.PickupGem);
            Info[14] = new Tile(Load("ShooterUp"), Vector2.Zero, Color.DarkSlateGray, 14, TileType.Shooter);
            Info[15] = new Tile(Load("ShooterRight"), Vector2.Zero, Color.DarkSlateGray, 15, TileType.Shooter);
            Info[16] = new Tile(Load("ShooterDown"), Vector2.Zero, Color.DarkSlateGray, 16, TileType.Shooter);
            Info[17] = new Tile(Load("ShooterLeft"), Vector2.Zero, Color.DarkSlateGray, 17, TileType.Shooter);
            Info[18] = new Tile(Load("Wall"), Vector2.Zero, Color.DarkMagenta, 18, TileType.Block);
            Info[19] = new Tile(Load("Powerups//FeatherFall"), Vector2.Zero, Color.White, 19, TileType.PickupPowerup);
            Info[20] = new Tile(Load("Powerups//Jump"), Vector2.Zero, Color.White, 20, TileType.PickupPowerup);
            Info[21] = new Tile(Load("Lever"), Vector2.Zero, Color.Black, 21, TileType.Toggleable);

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
             * 14 - DarkMagenta - Upwards
             * 
             * */
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                this.Exit();

            if (this.IsActive)
            {
                KeyboardCheck();
                MouseCheck();
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);
            spriteBatch.Begin();

            DrawTiles();

            if (Keyboard.GetState().IsKeyDown(Keys.Tab))
            {
                spriteBatch.DrawString(Debug, "X:" + X, new Vector2(50, 50), Color.DarkOrange);
                spriteBatch.DrawString(Debug, "Y:" + Y, new Vector2(50, 100), Color.DarkOrange);
                spriteBatch.DrawString(Debug, "Tiles:" + Tiles.ToArray().Length, new Vector2(50, 150), Color.Gray);
            }

            if (DataTile != null)
                if (DataTile.Type == TileType.Shooter)
                {
                    if (DataTile.Timer == 0)
                        spriteBatch.DrawString(Debug, "Shoot Rate:" + DataTile.Timer, new Vector2(30, 30), Color.DarkOrange);
                    else
                        spriteBatch.DrawString(Debug, "Shoot Rate:" + (double)DataTile.Timer / 1000 + " Seconds", new Vector2(30, 30), Color.DarkOrange);
                }
                else if (DataTile.Type == TileType.Toggleable)
                {
                    spriteBatch.DrawString(Debug, "Block X" + DataTile.lever_X, new Vector2(30, 30), Color.DarkOrange);
                    spriteBatch.DrawString(Debug, "Block Y" + DataTile.lever_Y, new Vector2(30, 60), Color.DarkOrange);
                }

            spriteBatch.End();
            base.Draw(gameTime);
        }

        private void KeyboardCheck()
        {
            if (KeyState == null)
                KeyState = Keyboard.GetState();

            PrevKeyState = KeyState;
            KeyState = Keyboard.GetState();

            if (KeyState.IsKeyDown(Keys.S) && PrevKeyState.IsKeyUp(Keys.S))
            {
                List<String> Contents = new List<String>();

                foreach (Tile T in Tiles)
                    if (T.Type != TileType.Shooter && T.Type != TileType.Toggleable)
                        Contents.Add(T.ID + " " + (T.Position.X / TILE_SIZE) + " " + (T.Position.Y / TILE_SIZE));
                    else if (T.Type == TileType.Shooter)
                        Contents.Add(T.ID + " " + (T.Position.X / TILE_SIZE) + " " + (T.Position.Y / TILE_SIZE) + " " + (int)T.Timer);
                    else if(T.Type == TileType.Toggleable)
                        Contents.Add(T.ID + " " + (T.Position.X / TILE_SIZE) + " " + (T.Position.Y / TILE_SIZE) + " " + T.lever_X + " " + T.lever_Y);

                File.WriteAllLines("Level.dat", Contents.ToArray());
            }

            if (Keyboard.GetState().IsKeyDown(Keys.C))
                Tiles.Clear();

            if (KeyState.IsKeyDown(Keys.A) && PrevKeyState.IsKeyUp(Keys.A) && this.IsActive && MouseState.X > -1 && MouseState.X < GraphicsDevice.Viewport.Width + 1 && MouseState.Y > -1 && MouseState.Y < GraphicsDevice.Viewport.Height + 1)
                AddTile(2);

            if (KeyState.IsKeyDown(Keys.L) && PrevKeyState.IsKeyUp(Keys.L))
            {
                String[] Stuff = File.ReadAllLines("Level.dat");
                Tiles.Clear();

                foreach (String s in Stuff)
                {
                    String[] Data = s.Split(' ');
                    int Time = 0;
                    int ID = Convert.ToInt32(Data[0]);

                    if (Data.Length >= 4)
                        Time = Convert.ToInt32(Data[3]);

                    if (Info[ID].Type == TileType.Shooter)
                        Tiles.Add(new Tile(Info[Convert.ToInt32(Data[0])].Texture, new Vector2(Convert.ToInt32(Data[1]) * TILE_SIZE, Convert.ToInt32(Data[2]) * TILE_SIZE), Info[Convert.ToInt32(Data[0])].Color, Info[Convert.ToInt32(Data[0])].ID, Info[Convert.ToInt32(Data[0])].Type) { Timer = Time });
                    else if (Info[ID].Type == TileType.Toggleable)
                        Tiles.Add(new Tile(Info[Convert.ToInt32(Data[0])].Texture, new Vector2(Convert.ToInt32(Data[1]) * TILE_SIZE, Convert.ToInt32(Data[2]) * TILE_SIZE), Info[Convert.ToInt32(Data[0])].Color, Info[Convert.ToInt32(Data[0])].ID, Info[Convert.ToInt32(Data[0])].Type) { lever_X = Convert.ToInt32(Data[3]), lever_Y = Convert.ToInt32(Data[4]) });
                    else
                        Tiles.Add(new Tile(Info[Convert.ToInt32(Data[0])].Texture, new Vector2(Convert.ToInt32(Data[1]) * TILE_SIZE, Convert.ToInt32(Data[2]) * TILE_SIZE), Info[Convert.ToInt32(Data[0])].Color, Info[Convert.ToInt32(Data[0])].ID, Info[Convert.ToInt32(Data[0])].Type));
                }
            }

            if (KeyState.IsKeyDown(Keys.B) && PrevKeyState.IsKeyUp(Keys.B))
            {
                for (int j = 0; j < 25; j++) //y
                {
                    for (int i = 0; i < 39; i++) //x
                    {
                        Tile newTile = null;
                        Tile newTile2 = null;

                        if (j == 0 || j == 24)
                            newTile = new Tile(Load("Wall"), new Vector2(i * TILE_SIZE, j * TILE_SIZE), Color.Black, 0, TileType.Block);
                        else if (i == 0)
                            newTile = new Tile(Load("Wall"), new Vector2(0, j * TILE_SIZE), Color.Black, 0, TileType.Block);
                        else if (i == 38)
                            newTile2 = new Tile(Load("Wall"), new Vector2(24 * TILE_SIZE, j * TILE_SIZE), Color.Black, 0, TileType.Block);

                        if (j == 0 || j == 24)
                            Tiles.Add(newTile);
                        else if (i == 0)
                            Tiles.Add(newTile);
                        else if (i == 38)
                            Tiles.Add(newTile2);

                        if (i == 24)
                        {
                            for (int k = 0; k < 25; k++)
                            {
                                if (k != 0 || k != 24)
                                    RemoveTile(24, k);
                            }
                        }

                        if (i == 38 && j == 24)
                        {
                            for (int k = 0; k < 24; k++)
                            {
                                if (k == 0)
                                    continue;

                                Tiles.Add(new Tile(Load("Wall"), new Vector2(38 * TILE_SIZE, k * TILE_SIZE), Color.Black, 0, TileType.Block));
                            }
                        }
                    }
                }

                Tiles.Add(new Tile(Load("Wall"), new Vector2(24 * TILE_SIZE, 0 * TILE_SIZE), Color.Black, 0, TileType.Block));
                Tiles.Add(new Tile(Load("Wall"), new Vector2(24 * TILE_SIZE, 24 * TILE_SIZE), Color.Black, 0, TileType.Block));
            }

            if (DataTile != null && KeyState.IsKeyDown(Keys.Right) && PrevKeyState.IsKeyUp(Keys.Right))
            {
                if (DataTile.Type == TileType.Shooter)
                    DataTile.Timer += 100;

                if (DataTile.Type == TileType.Toggleable)
                    DataTile.lever_X += 1;
            }

            if (DataTile != null && KeyState.IsKeyDown(Keys.Left) && PrevKeyState.IsKeyUp(Keys.Left))
            {
                if (DataTile.Type == TileType.Shooter)
                    if (DataTile.Timer != 0)
                        DataTile.Timer -= 100;

                if (DataTile.Type == TileType.Toggleable)
                    DataTile.lever_X -= 1;
            }

            if (DataTile != null && KeyState.IsKeyDown(Keys.Up) && PrevKeyState.IsKeyUp(Keys.Up))
            {
                if (DataTile.Type == TileType.Toggleable)
                    DataTile.lever_Y += 1;
            }

            if (DataTile != null && KeyState.IsKeyDown(Keys.Down) && PrevKeyState.IsKeyUp(Keys.Down))
            {
                if (DataTile.Type == TileType.Toggleable)
                    DataTile.lever_Y -= 1;
            }

            if (KeyState.IsKeyDown(Keys.V) && PrevKeyState.IsKeyUp(Keys.V))
                AddTile(3);

            if (KeyState.IsKeyDown(Keys.G) && PrevKeyState.IsKeyUp(Keys.G))
                AddTile(4);

            if (KeyState.IsKeyDown(Keys.I) && PrevKeyState.IsKeyUp(Keys.I))
                AddTile(5);

            if (KeyState.IsKeyDown(Keys.O) && PrevKeyState.IsKeyUp(Keys.O))
                AddTile(6);

            if (KeyState.IsKeyDown(Keys.T) && PrevKeyState.IsKeyUp(Keys.T))
                AddTile(14);

            if (KeyState.IsKeyDown(Keys.X) && PrevKeyState.IsKeyUp(Keys.X))
                AddTile(18);

            if (KeyState.IsKeyDown(Keys.Z) && PrevKeyState.IsKeyUp(Keys.Z))
                AddTile(1);

            if (KeyState.IsKeyDown(Keys.E) && PrevKeyState.IsKeyUp(Keys.E))
                AddTile(21);

            if (KeyState.IsKeyDown(Keys.G) && PrevKeyState.IsKeyUp(Keys.G) && KeyState.IsKeyDown(Keys.LeftShift) || KeyState.IsKeyDown(Keys.G) && PrevKeyState.IsKeyUp(Keys.G) && KeyState.IsKeyDown(Keys.LeftControl))
                ChangeTile("Gem");

            if (KeyState.IsKeyDown(Keys.I) && PrevKeyState.IsKeyUp(Keys.I) && KeyState.IsKeyDown(Keys.LeftShift) || KeyState.IsKeyDown(Keys.I) && PrevKeyState.IsKeyUp(Keys.I) && KeyState.IsKeyDown(Keys.LeftControl))
                ChangeTile("Door");

            if (KeyState.IsKeyDown(Keys.O) && PrevKeyState.IsKeyUp(Keys.O) && KeyState.IsKeyDown(Keys.LeftShift) || KeyState.IsKeyDown(Keys.O) && PrevKeyState.IsKeyUp(Keys.O) && KeyState.IsKeyDown(Keys.LeftControl))
                ChangeTile("Key");

            if (KeyState.IsKeyDown(Keys.T) && PrevKeyState.IsKeyUp(Keys.T) && KeyState.IsKeyDown(Keys.LeftShift) || KeyState.IsKeyDown(Keys.T) && PrevKeyState.IsKeyUp(Keys.T) && KeyState.IsKeyDown(Keys.LeftControl))
                ChangeTile("Turret");
        }

        private void MouseCheck()
        {
            if (MouseState == null)
                MouseState = Mouse.GetState();

            PrevMouseState = MouseState;
            MouseState = Mouse.GetState();

            int x = (int)(MouseState.X / TILE_SIZE);
            int y = (int)(MouseState.Y / TILE_SIZE);

            X = x;
            Y = y;

            if (MouseState.LeftButton == ButtonState.Pressed && PrevMouseState.LeftButton == ButtonState.Released && this.IsActive && MouseState.X > -1 && MouseState.X < GraphicsDevice.Viewport.Width + 1 && MouseState.Y > -1 && MouseState.Y < GraphicsDevice.Viewport.Height + 1 || MouseState.LeftButton == ButtonState.Pressed && this.IsActive && MouseState.X > -1 && MouseState.X < GraphicsDevice.Viewport.Width + 1 && MouseState.Y > -1 && MouseState.Y < GraphicsDevice.Viewport.Height + 1 && KeyState.IsKeyDown(Keys.LeftShift) || MouseState.LeftButton == ButtonState.Pressed && this.IsActive && MouseState.X > -1 && MouseState.X < GraphicsDevice.Viewport.Width + 1 && MouseState.Y > -1 && MouseState.Y < GraphicsDevice.Viewport.Height + 1 && KeyState.IsKeyDown(Keys.LeftControl))
                AddTile(0);

            if (MouseState.MiddleButton == ButtonState.Pressed && PrevMouseState.MiddleButton == ButtonState.Released && this.IsActive && MouseState.X > -1 && MouseState.X < GraphicsDevice.Viewport.Width + 1 && MouseState.Y > -1 && MouseState.Y < GraphicsDevice.Viewport.Height + 1)
                AddTile(1);

            if (MouseState.RightButton == ButtonState.Pressed && PrevMouseState.RightButton == ButtonState.Released && this.IsActive && MouseState.X > -1 && MouseState.X < GraphicsDevice.Viewport.Width + 1 && MouseState.Y > -1 && MouseState.Y < GraphicsDevice.Viewport.Height + 1 || MouseState.RightButton == ButtonState.Pressed && this.IsActive && MouseState.X > -1 && MouseState.X < GraphicsDevice.Viewport.Width + 1 && MouseState.Y > -1 && MouseState.Y < GraphicsDevice.Viewport.Height + 1 && KeyState.IsKeyDown(Keys.LeftShift) || MouseState.RightButton == ButtonState.Pressed && this.IsActive && MouseState.X > -1 && MouseState.X < GraphicsDevice.Viewport.Width + 1 && MouseState.Y > -1 && MouseState.Y < GraphicsDevice.Viewport.Height + 1 && KeyState.IsKeyDown(Keys.LeftControl))
            {
                Tile toDelete = null;

                foreach (Tile T in Tiles)
                    if (T.Position == new Vector2(x * TILE_SIZE, y * TILE_SIZE))
                        toDelete = T;

                Tiles.Remove(toDelete);
            }

            foreach (Tile T in Tiles)
                if (T.Position.X / TILE_SIZE == X && T.Position.Y / TILE_SIZE == Y && T.Type == TileType.Shooter)
                {
                    DataTile = T;
                    break;
                }
                else if (T.Position.X / TILE_SIZE == X && T.Position.Y / TILE_SIZE == Y && T.Type == TileType.Toggleable)
                {
                    DataTile = T;
                    break;
                }
                else
                    DataTile = null;
        }

        private void DrawTiles()
        {
            foreach (Tile T in Tiles)
                spriteBatch.Draw(T.Texture, T.Position, T.Color);
        }

        private void AddTile(int Tile)
        {
            int x = (int)(MouseState.X / TILE_SIZE);
            int y = (int)(MouseState.Y / TILE_SIZE);

            foreach (Tile T in Tiles)
                if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                    return;

            Tile newTile = new Tile(Info[Tile].Texture, new Vector2(x * TILE_SIZE, y * TILE_SIZE), Info[Tile].Color, Info[Tile].ID, Info[Tile].Type);

            Tiles.Add(newTile);
        }

        private void RemoveTile(int x, int y)
        {
            Tile toDelete = null;

            foreach (Tile T in Tiles)
                if ((int)(T.Position.X / TILE_SIZE) == x && (int)(T.Position.Y / TILE_SIZE) == y)
                    toDelete = T;

            Tiles.Remove(toDelete);
        }

        private void ChangeTile(String ID)
        {
            int x = (int)(MouseState.X / TILE_SIZE);
            int y = (int)(MouseState.Y / TILE_SIZE);

            int TileID = 0;

            foreach (Tile T in Tiles)
                if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                {
                    TileID = T.ID;
                    break;
                }

            foreach (Tile T in Tiles)
            {
                if (ID.Equals("Gem"))
                {
                    for (int i = 0; i < Info.Length; i++)
                    {
                        if (Info[i].Type == Info[TileID].Type && Info[i].ID > Info[TileID].ID)
                            if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                            {
                                T.ID = i;
                                T.Color = Info[i].Color;
                                return;
                            }
                    }

                    for (int i = 0; i < Info.Length; i++)
                    {
                        if (Info[i].Type == Info[TileID].Type)
                            if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                            {
                                T.ID = i;
                                T.Color = Info[i].Color;
                                return;
                            }
                    }
                }

                if (ID.Equals("Door"))
                {
                    for (int i = 0; i < Info.Length; i++)
                    {
                        if (Info[i].Type == Info[TileID].Type && Info[i].ID > Info[TileID].ID)
                            if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                            {
                                T.ID = i;
                                T.Color = Info[i].Color;
                                return;
                            }
                    }

                    for (int i = 0; i < Info.Length; i++)
                    {
                        if (Info[i].Type == Info[TileID].Type)
                            if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                            {
                                T.ID = i;
                                T.Color = Info[i].Color;
                                return;
                            }
                    }
                }

                if (ID.Equals("Key"))
                {
                    for (int i = 0; i < Info.Length; i++)
                    {
                        if (Info[i].Type == Info[TileID].Type && Info[i].ID > Info[TileID].ID)
                            if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                            {
                                T.ID = i;
                                T.Color = Info[i].Color;
                                break;
                            }
                    }

                    for (int i = 0; i < Info.Length; i++)
                    {
                        if (Info[i].Type == Info[TileID].Type)
                            if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                            {
                                T.ID = i;
                                T.Color = Info[i].Color;
                                break;
                            }
                    }
                }

                if (ID.Equals("Turret"))
                {
                    for (int i = 0; i < Info.Length; i++)
                    {
                        if (Info[i].Type == Info[TileID].Type && i > TileID)
                            if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                            {
                                T.ID = i;
                                T.Texture = Info[i].Texture;
                                T.Color = Info[i].Color;
                                return;
                            }
                    }

                    for (int i = 0; i < Info.Length; i++)
                    {
                        if (Info[i].Type == Info[TileID].Type)
                            if ((int)T.Position.X / TILE_SIZE == x && (int)T.Position.Y / TILE_SIZE == y)
                            {
                                T.ID = i;
                                T.Texture = Info[i].Texture;
                                T.Color = Info[i].Color;
                                break;
                            }
                    }
                }
            }
        }

        private Texture2D Load(String Texture)
        {
            return (Texture2D)Textures[Texture] ?? (Texture2D)Textures["Wall"];
        }
    }
}
