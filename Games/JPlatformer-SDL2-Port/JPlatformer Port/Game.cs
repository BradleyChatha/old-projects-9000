using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

using SdlDotNet.Core;
using SdlDotNet.Input;
using Graphics = SdlDotNet.Graphics;
using System.Drawing;

namespace JPlatformer_Port
{
    public class Game
    {
        public static Player        Player;
        public static Tile[,]       Tiles;
        public const  int           TileSize = 32;
        static String[]             LevelNames;

        public static List<Bullet>  Bullets = new List<Bullet>();

        public static bool          Debug = false;
        public static int           CurrentLevel = -1;

        public static Tile          StartTile;

        #region Mouse Block
        public static bool          MiddleMouseBlock = false;
        public static int           MMBTimer = 200;
        #endregion

        #region Non-Tile textures
        public static Graphics.Surface  ProjectileTexture;
        public static Graphics.Font     DebugFont;
        #endregion

        public static void Init()
        {
            TileInfo.RegisterTile(new Wall(Util.LoadImage("Resources//Wall.png"), Point.Empty), 0);
            TileInfo.RegisterTile(new Start(Util.LoadImage("Resources//Wall.png"), Point.Empty), 1);
            TileInfo.RegisterTile(new End(Util.LoadImage("Resources//Wall.png"), Point.Empty), 2);
            TileInfo.RegisterTile(new Spike(Util.LoadImage("Resources//Spike.png"), Point.Empty), 3);
            TileInfo.RegisterTile(new Shooter(Util.LoadImage("Resources//Sheets//Shooter.png"), Point.Empty, Shooter_Direction.Up), 4);
            TileInfo.RegisterTile(new tKey(Util.LoadImage("Resources//Key.png"), Point.Empty, Color.Aquamarine), 5);
            TileInfo.RegisterTile(new Door(Util.LoadImage("Resources//Door.png"), Point.Empty, Color.Aquamarine), 6);
            TileInfo.RegisterTile(new Checkpoint(Util.LoadImage("Resources//Wall.png"), Point.Empty), 7);

            Player = new Player(Util.LoadImage("Resources//Player.png"), Point.Empty);
            Player.Position = Util.CenterInScreen(Player);

            ProjectileTexture = Util.LoadImage("Resources//Sheets//ShooterProjectile.png");
            DebugFont = new Graphics.Font("arial.ttf", 24);

            LevelNames = File.ReadAllLines("Resources//Levels//Levels");
            ResetTiles();
            LoadMap();
        }

        private static void ResetTiles()
        {
            TileInteraction.UndoEvents();
            Tiles = new Tile[Program.VideoScreen.Height / TileSize, Program.VideoScreen.Width / TileSize];
        }

        public static void ResetPlayerPos()
        {
            Player.Position = new Point(StartTile.Position.X + (Player.Texture.Width / 2), StartTile.Position.Y + 8);
            Bullets.Clear();
            TileInteraction.UndoEvents();
        }

        public static void AddBullet(Shooter shooter)
        {
            Bullet toAdd = new Bullet(ProjectileTexture, Point.Empty, shooter.Direction);
            toAdd.Position = new Point(shooter.Position.X + 8, shooter.Position.Y + 8);

            Bullets.Add(toAdd);
        }

        public static void OpenDoors(tKey key)
        {
            foreach (Tile T in Tiles)
            {
                if (T != null)
                {
                    if (T.Type == Tile_Type.Door && ((Door)T).CID == key.CID)
                    {
                        TileInteraction.Interact(T.GetPoint(), key.GetPoint(), EVENT_DESC.KEYDOOR_OPEN);
                    }
                }
            }
        }

        public static void Draw()
        {
            for(int i =0; i < Bullets.ToArray().Length; i++)
            {
                Bullets[i].Draw();
            }

            for (int j = 0; j < Tiles.GetLength(0); j++)
            {
                for (int i = 0; i < Tiles.GetLength(1); i++)
                {
                    if (Tiles[j, i] == null)
                    {
                        continue;
                    }

                    if (Tiles[j, i].Type != Tile_Type.Start)
                    {
                        Tiles[j, i].Draw();
                    }
                    else
                    {
                        if (Debug && Tiles[j, i].Type == Tile_Type.Start)
                        {
                            Tiles[j, i].Draw();
                        }
                    }
                }
            }

            Player.Draw();

            if (Debug)
            {
                DebugDraw();
            }
        }

        public static void Update()
        {
            if (Keyboard.IsKeyPressed(Key.Escape))
            {
                Events.QuitApplication();
            }

            if (Keyboard.IsKeyPressed(Key.Tab))
            {
                Debug = true;
                Console.WriteLine("Debug ON");
            }

            for (int i = 0; i < Bullets.ToArray().Length; i++)
            {
                Bullets[i].Update();
            }

            Player.Update();

            for (int j = 0; j < Tiles.GetLength(0); j++)
            {
                for (int i = 0; i < Tiles.GetLength(1); i++)
                {
                    if (Tiles[j, i] == null)
                    {
                        continue;
                    }

                    Tiles[j, i].Update();
                }
            }

            if (Debug)
            {
                DebugUpdate();
            }
        }

        public static void LoadMap(bool NextMap = true)
        {
            ResetTiles();

            if (NextMap)
            {
                CurrentLevel++;
            }

            try
            {
                int PX = 0, PY = 0;

                using (BinaryReader br = new BinaryReader(new FileStream("Resources//Levels//" + LevelNames[CurrentLevel], FileMode.Open)))
                {
                    int TileCount = br.ReadInt32();
                    int TileID;
                    int X, Y;
                    Tile T;

                    for (int i = 0; i < TileCount; i++)
                    {
                        TileID = br.ReadInt32();
                        X = br.ReadInt32();
                        Y = br.ReadInt32();

                        T = (Tile)TileInfo.GetTile(TileID).Clone();
                        T.Position.X = X * TileSize;
                        T.Position.Y = Y * TileSize;

                        if (T.Type == Tile_Type.Start)
                        {
                            PX = X;
                            PY = Y;
                        }
                        else if (T.Type == Tile_Type.Shooter)
                        {
                            T = new Shooter(TileInfo.GetTile(TileID).Texture, T.Position, (Shooter_Direction)br.ReadInt32(), br.ReadInt32());
                        }
                        else if (T.Type == Tile_Type.Door)
                        {
                            Door T2 = (Door)T;
                            T2.SetCID(Color.FromArgb(br.ReadByte(), br.ReadByte(), br.ReadByte()));
                        }
                        else if (T.Type == Tile_Type.Key)
                        {
                            tKey T2 = (tKey)T;
                            T2.SetCID(Color.FromArgb(br.ReadByte(), br.ReadByte(), br.ReadByte()));
                        }

                        Tiles[Y, X] = T;
                    }
                }

                StartTile = Tiles[PY, PX];
                ResetPlayerPos();
            }
            catch (IndexOutOfRangeException ex)
            {
                throw;
            }
            catch (Exception e)
            {
                File.WriteAllText("Error.txt", e.Message + "\n" + e.Source + "\n" + e.StackTrace);
            }
        }

        private static void DebugDraw()
        {
            int X = Mouse.MousePosition.X / TileSize;
            int Y = Mouse.MousePosition.Y / TileSize;
            Tile T = null;

            if (Tiles[Y, X] != null)
            {
                T = Tiles[Y, X];
            }

            if (T != null)
            {
                if (T.Type == Tile_Type.Shooter)
                {
                    Util.DrawString("Shooter Timer = " + (((Shooter)T).ShootInterval / (double)1000) + " seconds", DebugFont, new Point(Mouse.MousePosition.X, Mouse.MousePosition.Y - 24), Color.Violet);
                }

                if (Keyboard.IsKeyPressed(Key.Space))
                {
                    T.DebugDraw();
                }
            }
        }

        private static void DebugUpdate()
        {
            int X = Mouse.MousePosition.X / TileSize;
            int Y = Mouse.MousePosition.Y / TileSize;

            if (Keyboard.IsKeyPressed(Key.S))
            {
                String File2 = "Resources//Levels//Level.dat";

                if (!LevelNames[CurrentLevel].Equals("Level.dat") && CurrentLevel < LevelNames.Length)
                {
                    File2 = "Resources//Levels//" + LevelNames[CurrentLevel];
                }

                using (BinaryWriter bw = new BinaryWriter(new FileStream(File2, FileMode.Create)))
                {
                    int Count = 0;
                    bw.Write((int)0);

                    for (int j = 0; j < Tiles.GetLength(0); j++)
                    {
                        for (int i = 0; i < Tiles.GetLength(1); i++)
                        {
                            if (Tiles[j, i] == null)
                            {
                                continue;
                            }
                            Count++;

                            if (Tiles[j, i].Type == Tile_Type.Shooter)
                            {
                                bw.Write(Tiles[j, i].ID);
                                bw.Write(i);
                                bw.Write(j);
                                bw.Write((int)((Shooter)Tiles[j, i]).Direction);
                                bw.Write(((Shooter)Tiles[j, i]).ShootInterval);

                                continue;
                            }
                            else if (Tiles[j, i].Type == Tile_Type.Door || Tiles[j, i].Type == Tile_Type.Key)
                            {
                                if (Tiles[j, i].Type == Tile_Type.Door)
                                {
                                    Door T = (Door)Tiles[j, i];

                                    bw.Write(T.ID);
                                    bw.Write(i);
                                    bw.Write(j);
                                    bw.Write(new byte[] { T.CID.R, T.CID.G, T.CID.B });
                                }
                                else
                                {
                                    tKey T = (tKey)Tiles[j, i];

                                    bw.Write(T.ID);
                                    bw.Write(i);
                                    bw.Write(j);
                                    bw.Write(new byte[] { T.CID.R, T.CID.G, T.CID.B });
                                }

                                continue;
                            }

                            bw.Write(Tiles[j, i].ID);
                            bw.Write(i);
                            bw.Write(j);
                        }
                    }

                    bw.BaseStream.Position = 0;
                    bw.Write(Count);
                }
            }

            #region Mouse
            if (MiddleMouseBlock)
            {
                MMBTimer -= (int)Util.GameTime.ElapsedMilliseconds;

                if (MMBTimer <= 0)
                {
                    MMBTimer = 100;
                    MiddleMouseBlock = false;
                }
            }

            if (Mouse.IsButtonPressed(MouseButton.SecondaryButton))
            {
                Tiles[Y, X] = null;

                Console.WriteLine("Tile[{0}, {1}] set to {2}", X, Y, "Null");
                return;
            }

            if (Mouse.IsButtonPressed(MouseButton.PrimaryButton))
            {
                Player.Position = Mouse.MousePosition;
                if (Player.Position.Y % 2 == 1)
                {
                    Player.Position.Y++;
                }

                if (Player.Position.X % 2 == 1)
                {
                    Player.Position.X++;
                }
                return;
            }

            if (Mouse.IsButtonPressed(MouseButton.MiddleButton) && !MiddleMouseBlock)
            {
                if (Tiles[Y, X] != null)
                {
                    Tile_Type TT = Tiles[Y, X].Type;

                    if (TT == Tile_Type.Shooter)
                    {
                        MiddleMouseBlock = true;

                        Shooter T = (Shooter)Tiles[Y, X];

                        if (((int)T.Direction) == 3)
                        {
                            T.Direction = (Shooter_Direction)0;
                        }
                        else
                        {
                            T.Direction++;
                        }
                    }
                }
            }

            // These 2 keyboard functions use the MMBBlock flag, meaning they belong in this region

            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                if (Tiles[Y, X] != null && !MiddleMouseBlock)
                {
                    if (Tiles[Y, X].Type == Tile_Type.Shooter)
                    {
                        Shooter T = (Shooter)Tiles[Y, X];
                        T.ShootInterval += 100;

                        if (Keyboard.IsKeyPressed(Key.LeftShift) || Keyboard.IsKeyPressed(Key.RightShift))
                        {
                            T.ShootInterval += 400;
                        }

                        Tiles[Y, X] = T;

                        MiddleMouseBlock = true;
                    }
                }
            }

            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                if (Tiles[Y, X] != null && !MiddleMouseBlock)
                {
                    if (Tiles[Y, X].Type == Tile_Type.Shooter)
                    {
                        Shooter T = (Shooter)Tiles[Y, X];

                        if (T.ShootInterval > 0)
                        {
                            T.ShootInterval -= 100;

                            if (Keyboard.IsKeyPressed(Key.LeftShift) || Keyboard.IsKeyPressed(Key.RightShift))
                            {
                                T.ShootInterval -= 400;
                            }
                        }
                        
                        if(T.ShootInterval < 0)
                        {
                            T.ShootInterval = 0;
                        }

                        Tiles[Y, X] = T;

                        MiddleMouseBlock = true;
                    }
                }
            }
            #endregion

            #region Keyboard
            if (Keyboard.IsKeyPressed(Key.Minus))
            {
                Player.Position.Y--;
            }

            if (Keyboard.IsKeyPressed(Key.Space))
            {
                if (Tiles[Y, X] != null)
                {
                    Console.WriteLine("Tile[{0}, {1}] X: {3} | Y: {2}", Y, X, Y * TileSize, X * TileSize);
                }
            }

            #region Number Modifiers
            if (Keyboard.IsKeyPressed(Key.One))
            {
                if (Tiles[Y, X] != null)
                {
                    if (Tiles[Y, X].Type == Tile_Type.Door)
                    {
                        Door T = (Door)Tiles[Y, X];
                        T.SetCID(Color.DarkOrange);
                    }

                    if (Tiles[Y, X].Type == Tile_Type.Key)
                    {
                        tKey T = (tKey)Tiles[Y, X];
                        T.SetCID(Color.DarkOrange);
                    }
                }
            }

            if (Keyboard.IsKeyPressed(Key.Two))
            {
                if (Tiles[Y, X] != null)
                {
                    Color NumberColor = Color.DarkRed;

                    if (Tiles[Y, X].Type == Tile_Type.Door)
                    {
                        Door T = (Door)Tiles[Y, X];
                        T.SetCID(NumberColor);
                    }

                    if (Tiles[Y, X].Type == Tile_Type.Key)
                    {
                        tKey T = (tKey)Tiles[Y, X];
                        T.SetCID(NumberColor);
                    }
                }
            }
            #endregion

            #region Place Tile
            if (Keyboard.IsKeyPressed(Key.W))
            {
                Wall toAdd = new Wall(TileInfo.GetTile(0).Texture, Point.Empty);
                toAdd.Position.X = (X * TileSize);
                toAdd.Position.Y = (Y * TileSize);

                Tiles[Y, X] = toAdd;

                Console.WriteLine("Tile[{0}, {1}] set to {2}", X, Y, 0);
                return;
            }

            if (Keyboard.IsKeyPressed(Key.R))
            {
                Start toAdd = new Start(TileInfo.GetTile(1).Texture, Point.Empty);
                toAdd.Position.X = (X * TileSize);
                toAdd.Position.Y = (Y * TileSize);

                Tiles[Y, X] = toAdd;

                Console.WriteLine("Tile[{0}, {1}] set to {2}", X, Y, 1);
            }

            if (Keyboard.IsKeyPressed(Key.E))
            {
                End toAdd = new End(TileInfo.GetTile(2).Texture, Point.Empty);
                toAdd.Position.X = (X * TileSize);
                toAdd.Position.Y = (Y * TileSize);

                Tiles[Y, X] = toAdd;

                Console.WriteLine("Tile[{0}, {1}] set to {2}", X, Y, 2);
            }

            if (Keyboard.IsKeyPressed(Key.T))
            {
                Spike toAdd = new Spike(TileInfo.GetTile(3).Texture, Point.Empty);
                toAdd.Position.X = (X * TileSize);
                toAdd.Position.Y = (Y * TileSize);

                Tiles[Y, X] = toAdd;

                Console.WriteLine("Tile[{0}, {1}] set to {2}", X, Y, 3);
            }

            if (Keyboard.IsKeyPressed(Key.Y))
            {
                Shooter toAdd = new Shooter(TileInfo.GetTile(4).Texture, Point.Empty, Shooter_Direction.Up);
                toAdd.Position.X = (X * TileSize);
                toAdd.Position.Y = (Y * TileSize);

                Tiles[Y, X] = toAdd;

                Console.WriteLine("Tile[{0}, {1}] set to {2}:{3}", X, Y, 4, (int)toAdd.Direction);
            }

            if (Keyboard.IsKeyPressed(Key.D))
            {
                Door toAdd = new Door(TileInfo.GetTile(6).Texture, Point.Empty, Color.DarkOrange);
                toAdd.Position.X = (X * TileSize);
                toAdd.Position.Y = (Y * TileSize);

                Tiles[Y, X] = toAdd;

                Console.WriteLine("Tile[{0}, {1}] set to {2}", X, Y, 6);
            }

            if (Keyboard.IsKeyPressed(Key.F))
            {
                tKey toAdd = new tKey(TileInfo.GetTile(5).Texture, Point.Empty, Color.DarkOrange);
                toAdd.Position.X = (X * TileSize);
                toAdd.Position.Y = (Y * TileSize);

                Tiles[Y, X] = toAdd;

                Console.WriteLine("Tile[{0}, {1}] set to {2}", X, Y, 5);
            }

            if (Keyboard.IsKeyPressed(Key.C))
            {
                Checkpoint toAdd = new Checkpoint(TileInfo.GetTile(7).Texture, Point.Empty);
                toAdd.Position.X = (X * TileSize);
                toAdd.Position.Y = (Y * TileSize);

                Tiles[Y, X] = toAdd;

                Console.WriteLine("Tile[{0}, {1}] set to {2}", X, Y, 7);
            }
            #endregion
            #endregion
        }
    }
}
