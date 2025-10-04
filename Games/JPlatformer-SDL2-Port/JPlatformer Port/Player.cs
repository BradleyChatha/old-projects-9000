using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SdlDotNet.Core;
using SdlDotNet.Input;
using SdlDotNet.Graphics;
using System.Drawing;

//#error STOP PLAYER FROM CLIPPING INTO WALLS

/* BUGS::
 * 
 * If you jump, wait for the timer to run out, move into a wall and jump again, you're able to jump without touching the ground, just a wall
 * 
 * ::BUGS
 * */

namespace JPlatformer_Port
{
    public class Player : Entity2D
    {
        public int Speed = 4;
        public int Gravity = 4;
        public SdlDotNet.Graphics.Font Debug;

        public bool OnGround = false;
        public bool CollideLeft = false;
        public bool CollideRight = false;
        public bool Jumping = false;

        public Tile CollideTile;

        int SX, SY, MX, MY;

        public long TimerReset, Timer;

        public Player(Surface texture, Point position)
        {
            this.Texture = texture;
            this.Position = position;
            this.Debug = new SdlDotNet.Graphics.Font("arial.ttf", 24);
            this.TimerReset = Timer = 500;
            this.ResetTile();
        }

        private void ResetTile()
        {
            CollideTile = new Wall(TileInfo.GetTile(0).Texture, Point.Empty);
        }

        public override void Draw()
        {
            base.Draw();

            if (Game.Debug)
            {
                Util.DrawString("SX:" + (SX / Game.TileSize), Debug, new Point(5, 5), Color.Violet);
                Util.DrawString("SY:" + (SY / Game.TileSize), Debug, new Point(5, 40), Color.Violet);
                Util.DrawString("MX:" + (MX / Game.TileSize), Debug, new Point(5, 75), Color.Violet);
                Util.DrawString("MY:" + (MY / Game.TileSize), Debug, new Point(5, 110), Color.Violet);
                Util.DrawString("X:" + Position.X, Debug, new Point(5, 145), Color.Violet);
                Util.DrawString("Y:" + Position.Y, Debug, new Point(5, 180), Color.Violet);
            }
        }

        private bool NotNullOrNonSolid(int Y, int X)
        {
            if (Game.Tiles[Y, X] != null)
            {
                if (Game.Tiles[Y, X].Type == Tile_Type.Solid || Game.Tiles[Y, X].Type == Tile_Type.End || Game.Tiles[Y, X].Type == Tile_Type.Shooter || (Game.Tiles[Y, X].Type == Tile_Type.Door && ((Door)Game.Tiles[Y, X]).Locked))
                {
                    CollideTile = Game.Tiles[Y, X];
                    return true;
                }
            }

            return false;
        }

        public override void Update()
        {
            #region Collisions
            SX = Position.X + Texture.Width;
            SY = Position.Y + Texture.Height;
            MX = Mouse.MousePosition.X;
            MY = Mouse.MousePosition.Y;

            try
            {
                if (NotNullOrNonSolid((SY + 1) / Game.TileSize, Position.X / Game.TileSize) || (NotNullOrNonSolid((SY + 1) / Game.TileSize, SX / Game.TileSize) && !CollideRight)) 
                    // Bottom collision, from bottom right to bottom left, (Clips + Causes collisions errors in other places) FIXED
                {
                    OnGround = true;
                    Console.WriteLine("OnGround TRUE");

                    TileCollide();

                    while ((Position.Y + Texture.Height - 1) / Game.TileSize > Position.Y / Game.TileSize) 
                        // Prevents Clipping and collision errors
                    {
                        Position.Y -= 1;
                    }
                }
                else
                {
                    OnGround = false;
                }

                if (NotNullOrNonSolid(Position.Y / Game.TileSize, (Position.X - 1) / Game.TileSize) || (NotNullOrNonSolid((SY + 1) / Game.TileSize, (Position.X - 1) / Game.TileSize) && !OnGround)) 
                    // Left Collision, Clipping, no collision errors known
                {
                    CollideLeft = true;
                    Console.WriteLine("CollideLeft TRUE");

                    TileCollide();

                    while ((Position.X / Game.TileSize) < (Position.X + Texture.Width) / Game.TileSize)
                        // Prevents Clipping
                    {
                        Position.X += 1;
                    }
                }
                else
                {
                    CollideLeft = false;
                }

                if (NotNullOrNonSolid(Position.Y / Game.TileSize, (SX / Game.TileSize)) || (NotNullOrNonSolid((SY + 1) / Game.TileSize, (SX + 1) / Game.TileSize) && !OnGround))
                    // Right Collision, No clipping, (possibly causing a top collision error) FIXED
                {
                    CollideRight = true;
                    Console.WriteLine("CollideRight TRUE");
                    TileCollide();
                }
                else
                {
                    CollideRight = false;
                }

                if (NotNullOrNonSolid((Position.Y - 1) / Game.TileSize, Position.X / Game.TileSize) || (NotNullOrNonSolid((Position.Y - 1) / Game.TileSize, (SX + 1) / Game.TileSize) && !CollideRight))
                    // Top collision
                {
                    TileCollide();
                    Timer = 0;
                }
            }
            catch (IndexOutOfRangeException ex)
            {
            }
            #endregion

            #region Movement
            if (Keyboard.IsKeyPressed(Key.LeftArrow) || Keyboard.IsKeyPressed(Key.A))
            {
                if(!CollideLeft)
                    this.Position.X -= Speed;
            }

            if (Keyboard.IsKeyPressed(Key.RightArrow) || Keyboard.IsKeyPressed(Key.D))
            {
                if(!CollideRight)
                    this.Position.X += Speed;
            }

            if (Keyboard.IsKeyPressed(Key.W) || Keyboard.IsKeyPressed(Key.UpArrow))
            {
                if (OnGround && !Jumping)
                {
                    Jumping = true;
                }
            }

            if (this.Position.Y > Program.VideoScreen.Height)
            {
                this.Position.Y = -34;
            }

            if (Jumping)
            {
                this.Timer -= Util.GameTime.ElapsedMilliseconds;

                if (!Keyboard.IsKeyPressed(Key.W) && !Keyboard.IsKeyPressed(Key.UpArrow))
                {
                    Timer = 0;
                }

                if (Timer <= 0)
                {
                    Jumping = false;
                    this.Timer = TimerReset;
                }

                this.Position.Y -= Speed;
            }

            if (!OnGround && !Jumping)
            {
                this.Position.Y += Gravity;
            }
            #endregion
        }

        public override Sprite2D Clone()
        {
            throw new NotImplementedException();
        }

        public bool InCell(int x, int y)
        {
            return ((this.Position.X / Game.TileSize == x) && (this.Position.Y / Game.TileSize == y));
        }

        private void TileCollide()
        {
            if (CollideTile.Type == Tile_Type.End)
            {
                Game.LoadMap(true);
                ResetTile();
            }
        }
    }
}
