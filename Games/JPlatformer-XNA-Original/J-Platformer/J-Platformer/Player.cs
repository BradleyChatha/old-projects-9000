using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace J_Platformer
{
    public class Player
    {
        public Texture2D Texture;
        public Vector2 Position;
        public Color Color;
        public int ID;
        public int Score = 0;
        public int Ichi = 0;
        public int x;
        public int y;

        private float Speed = 2f;
        private float Gravity = 4f;
        private float JumpSpeed = 4f;

        private const double TIMER_TIME = 500;

        private double _Timer = TIMER_TIME;

        public bool shouldRender = false;
        public bool onSolidGround = false;
        public bool hasStopped = true;

        public bool canWalkRight = true;
        public bool canWalkLeft = true;
        public bool canJump = true;
        public bool inAir = false;

        public bool isMoving = false;

        public int Powerup = 0;

        public KeyboardState Key;
        public KeyboardState PrevKey;

        public event EventHandler hitSpike;
        public event EventHandler openDoor;
        public event EventHandler playSound;
        public event EventHandler Toggle;

        public Tile Checkpoint = null;

        Rectangle PlayerBottom;
        Rectangle PlayerTop;
        Rectangle PlayerRight;
        Rectangle PlayerLeft;

        public Player(Texture2D Texture, Vector2 Position, Color Color, int ID)
        {
            this.Texture = Texture;
            this.Position = Position;
            this.Color = Color;
            this.ID = ID;
            Key = Keyboard.GetState();
        }

        public void Update(GameTime gameTime, List<Tile> Tiles, GraphicsDevice GraphicsDevice, List<Projectile> Projectiles, bool LastMap, ref int PX, ref int PY, ref bool OnGround, ref bool WalkRight, ref bool WalkLeft, ref bool CanJump)
        {
            PrevKey = Key;
            Key = Keyboard.GetState();

            x = (int)Position.X;
            y = (int)Position.Y;

            PlayerBottom = new Rectangle(x + 1, y + Texture.Height + 1, 15, 1);
            PlayerTop = new Rectangle(x + 1, y, 15, 1);
            PlayerRight = new Rectangle(x + Texture.Width, y + 1, 1, 15);
            PlayerLeft = new Rectangle(x - 1, y + 1, -1, 15);

            if (Score != Ichi - 20)
                if (Score < Ichi || Score > Ichi)
                    Score = Ichi - 20;

            for (int i = 0; i < Tiles.ToArray().Length; i++)
            {
                Tile T = Tiles[i];

                Rectangle WallBox = new Rectangle((int)T.Position.X, (int)T.Position.Y, T.Texture.Width, T.Texture.Height);

                if (T.isSolid)
                {
                    if (PlayerBottom.Intersects(WallBox))
                        onSolidGround = true;

                    if (PlayerTop.Intersects(WallBox))
                        inAir = false;

                    if (PlayerRight.Intersects(WallBox))
                        canWalkRight = false;

                    if (PlayerLeft.Intersects(WallBox))
                        canWalkLeft = false;

                    if (onSolidGround)
                        canJump = true;
                }

                if (Intersects(2, T, WallBox))
                    hasStopped = true;

                if (T.Type == TileType.Killable)
                    if (Intersects(T.ID, T, WallBox))
                        hitSpike(this, null);

                if (T.Type == TileType.PickupGem)
                    if (T.shouldRender)
                        if (Intersects(T.ID, T, WallBox))
                        {
                            Score += T.GemScore;
                            Ichi = Score + 20;
                            T.shouldRender = false;
                            playSound("Gem", null);
                        }

                if (T.Type == TileType.Key)
                    if (T.shouldRender)
                        if (Intersects(T.ID, T, WallBox))
                            openDoor(T.DoorKeyID, null);

                if (T.Type == TileType.PickupPowerup)
                    if (T.shouldRender)
                        if (Intersects(T.ID, T, WallBox))
                        {
                            T.shouldRender = false;
                            Powerup = T.Power;
                        }

                if (T.Type == TileType.Checkpoint)
                    if (T.shouldRender)
                        if (Intersects(T.ID, T, WallBox))
                        {
                            if (Checkpoint != null && Checkpoint != T)
                                Checkpoint.Color = Color.DarkMagenta;

                            Checkpoint = T;
                            T.Color = Color.Magenta;
                        }

                if(T.Type == TileType.Toggleable)
                    if(T.shouldRender)
                        if (Intersects(T.ID, T, WallBox) && T.canToggle && !T.startTimer)
                        {
                            if (T.setAsDisabled)
                            {
                                Toggle(new int[] { T.lever_X, T.lever_Y, 0 }, null);
                                T.Color = Color.DarkRed;
                                T.startTimer = true;
                                T.setAsDisabled = false;
                            }
                            else
                            {
                                Toggle(new int[] { T.lever_X, T.lever_Y, 1 }, null);
                                T.Color = Color.DarkBlue;
                                T.startTimer = true;
                                T.setAsDisabled = true;
                            }
                        }
            }

            for (int i = 0; i < Projectiles.ToArray().Length; i++)
            {
                Projectile Project = Projectiles[i];

                if (Project.shouldRender)
                    if (new Rectangle((int)Project.Position.X, (int)Project.Position.Y, Project.Texture.Width, Project.Texture.Height).Intersects(new Rectangle((int)Position.X, (int)Position.Y, Texture.Width, Texture.Height)))
                        hitSpike(this, null);
            }

            //START: Powerup Logic
            if (Powerup == Powerups.FeatherFall)
                Gravity = 2f;
            else
                Gravity = 4f;

            if (!inAir && Powerup == Powerups.High_Jump)
                _Timer = 800;
            else if (!inAir)
                _Timer = TIMER_TIME;

            if (Powerup == Powerups.Colorless)
            {
                Color.R = 0;
                Color.B = 0;
                Color.G = 0;
            }
            else
                Color = Color.White;
            //END: Powerup Logic


            //START: Keeping the player in bounds
            if (Position.Y > GraphicsDevice.Viewport.Height)
                Position.Y = -16;

            if (Position.X >= GraphicsDevice.Viewport.Width - 2)
            {
                Position.X = -14 + 1;
                Position.Y -= Gravity;
            }

            if (Position.X < -15)
            {
                Position.X = GraphicsDevice.Viewport.Width - 5;
                Position.Y -= Gravity;
            }

            if (Position.Y < -17)
                Position.Y = GraphicsDevice.Viewport.Width + 14;
            //END: Keeping the player in bounds

            //START: Input
            if (!onSolidGround && !inAir)
                Position.Y += Gravity;

            if (Keyboard.GetState().IsKeyDown(Keys.Left) && canWalkLeft && !LastMap || Keyboard.GetState().IsKeyDown(Keys.Left) && canWalkLeft && LastMap)
            {
                Position.X -= Speed;
                isMoving = true;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Right) && canWalkRight && Position.X < GraphicsDevice.Viewport.Width && !LastMap || Keyboard.GetState().IsKeyDown(Keys.Right) && canWalkRight && LastMap)
            {
                Position.X += Speed;
                isMoving = true;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Up) && canJump && onSolidGround && PrevKey.IsKeyUp(Keys.Up))
            {
                inAir = true;
                isMoving = true;
            }

            if (Position.X % 2 == 1)
                Position.X += 1;
            //END: Input

            //START: Jump function
            if (inAir)
            {
                _Timer -= gameTime.ElapsedGameTime.TotalMilliseconds;

                if (_Timer > 0)
                    Position.Y -= JumpSpeed;
            }

            if (_Timer < 0)
            {
                inAir = false;
                _Timer = TIMER_TIME;
            }

            if (!canJump && !canWalkLeft && !canWalkRight && onSolidGround)
                Position.Y += Texture.Height;
            //END: Jump Function

            PX = (int)Position.X;
            PY = (int)Position.Y;
            OnGround = onSolidGround;
            WalkLeft = canWalkLeft;
            WalkRight = canWalkRight;
            CanJump = inAir;

            onSolidGround = false;
            canWalkRight = true;
            canWalkLeft = true;
            canJump = true;

            if (!inAir)
                _Timer = TIMER_TIME;
        }

        private bool Intersects(int ID, Tile T, Rectangle WallBox)
        {
            if (T.ID == ID && PlayerBottom.Intersects(WallBox) || T.ID == ID && PlayerLeft.Intersects(WallBox) || T.ID == ID && PlayerTop.Intersects(WallBox) || T.ID == ID && PlayerRight.Intersects(WallBox))
                return true;
            else
                return false;
        }
    }
}
