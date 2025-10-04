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
    class Player
    {
        public Texture2D Texture;
        public Vector2 Position;
        public Color Color;
        public int ID;
        public int Score = 0;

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

        public KeyboardState Key;
        public KeyboardState PrevKey;

        public event EventHandler hitSpike;

        public Player(Texture2D Texture, Vector2 Position, Color Color, int ID)
        {
            this.Texture = Texture;
            this.Position = Position;
            this.Color = Color;
            this.ID = ID;
            Key = Keyboard.GetState();
        }

        public void Update(GameTime gameTime, List<Tile> Tiles, GraphicsDevice GraphicsDevice, bool LastMap)
        {
            PrevKey = Key;
            Key = Keyboard.GetState();

            int x = (int)Position.X;
            int y = (int)Position.Y;

            Rectangle PlayerBottom = new Rectangle(x + 2, y + Texture.Height, 12, 1);
            Rectangle PlayerTop = new Rectangle(x + 2, y, 12, 1);
            Rectangle PlayerRight = new Rectangle(x + Texture.Width, y + 2, 1, 12);
            Rectangle PlayerLeft = new Rectangle(x, y + 2, 1, 12);

            for(int i = 0; i < Tiles.ToArray().Length; i++)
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

                if (T.ID == 2 && PlayerBottom.Intersects(WallBox) || T.ID == 2 && PlayerLeft.Intersects(WallBox) || T.ID == 2 && PlayerTop.Intersects(WallBox) || T.ID == 2 && PlayerRight.Intersects(WallBox))
                    hasStopped = true;

                if (T.ID == 3 && PlayerBottom.Intersects(WallBox) || T.ID == 3 && PlayerLeft.Intersects(WallBox) || T.ID == 3 && PlayerTop.Intersects(WallBox) || T.ID == 3 && PlayerRight.Intersects(WallBox))
                    hitSpike(this, null);

                if (T.ID == 4 && PlayerBottom.Intersects(WallBox) || T.ID == 4 && PlayerLeft.Intersects(WallBox) || T.ID == 4 && PlayerTop.Intersects(WallBox) || T.ID == 4 && PlayerRight.Intersects(WallBox))
                    if (T.shouldRender)
                    {
                        Score++;
                        T.shouldRender = false;
                    }
            }

            if (Position.Y > GraphicsDevice.Viewport.Height)
                Position.Y = -16;

            if (Position.X > GraphicsDevice.Viewport.Width + 17 && LastMap)
                Position.X = -16;

            if (Position.X < -17 && LastMap)
                Position.X = GraphicsDevice.Viewport.Width + 16;

            if (Position.X > GraphicsDevice.Viewport.Width - 16 && !LastMap)
                canWalkRight = false;

            if (!onSolidGround && !inAir)
                Position.Y += Gravity;

            if (Keyboard.GetState().IsKeyDown(Keys.Left) && canWalkLeft && Position.X > 0 && !LastMap || Keyboard.GetState().IsKeyDown(Keys.Left) && canWalkLeft && LastMap)
                Position.X -= Speed;
            if (Keyboard.GetState().IsKeyDown(Keys.Right) && canWalkRight && Position.X < GraphicsDevice.Viewport.Width && !LastMap || Keyboard.GetState().IsKeyDown(Keys.Right) && canWalkRight && LastMap)
                Position.X += Speed;
            if (Keyboard.GetState().IsKeyDown(Keys.Up) && canJump && onSolidGround && PrevKey.IsKeyUp(Keys.Up))
                inAir = true;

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

            onSolidGround = false;
            canWalkRight = true;
            canWalkLeft = true;
            canJump = true;
        }
    }
}
