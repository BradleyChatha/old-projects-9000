using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace JLights
{
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        Texture2D Lit;

        SpriteFont Font;

        Color Red;
        Color Blue;
        Color Green;
        Color Purple;

        Vector2 RedPos;
        Vector2 BluePos;
        Vector2 GreenPos;
        Vector2 PurplePos;

        List<int> Order = new List<int>();

        const int RedNum = 0;
        const int BlueNum = 1;
        const int GreenNum = 2;
        const int PurpleNum = 3;

        bool Think = true;
        bool Time = false;
        bool canRun = false;

        float Timer = 2000f;
        float Timer2 = 0f;

        int Ticks = 3;
        int RanTicks = 0;
        int Index = 0;

        int Score = 0;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            this.IsMouseVisible = true;

            graphics.PreferredBackBufferHeight = 400;
            graphics.PreferredBackBufferWidth = 600;
        }

        protected override void Initialize()
        {

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            Lit = load<Texture2D>("Lit");
            Font = load<SpriteFont>("Debug");

            Red = Color.DarkRed;
            Blue = Color.DarkBlue;
            Green = Color.DarkGreen;
            Purple = Color.Purple;

            RedPos = new Vector2((GraphicsDevice.Viewport.Width / 2) - ((int)(Lit.Width * 1.2)), (GraphicsDevice.Viewport.Height / 2) - ((int)(Lit.Height * 1.2)));
            GreenPos = new Vector2((GraphicsDevice.Viewport.Width / 2), (GraphicsDevice.Viewport.Height / 2) - ((int)(Lit.Height * 1.2)));
            PurplePos = new Vector2((GraphicsDevice.Viewport.Width / 2) - ((int)(Lit.Width * 1.2)), ((int)(GraphicsDevice.Viewport.Height / 2)));
            BluePos = new Vector2((GraphicsDevice.Viewport.Width / 2), ((int)(GraphicsDevice.Viewport.Height / 2)));
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                this.Exit();

            if (canRun)
            {
                if (Think && RanTicks != Ticks)
                {
                    Random Rand = new Random();
                    int New = Rand.Next(4);

                    if (New == RedNum)
                    {
                        Red = Color.Red;

                        Think = false;
                        Time = true;

                        Order.Add(RedNum);
                    }

                    if (New == BlueNum)
                    {
                        Blue = Color.Blue;

                        Think = false;
                        Time = true;

                        Order.Add(BlueNum);
                    }

                    if (New == PurpleNum)
                    {
                        Purple = Color.DeepPink;

                        Think = false;
                        Time = true;

                        Order.Add(PurpleNum);
                    }

                    if (New == GreenNum)
                    {
                        Green = Color.Green;

                        Think = false;
                        Time = true;

                        Order.Add(GreenNum);
                    }

                    RanTicks++;
                }

                if (RanTicks == Ticks && Timer2 <= 0)
                {
                    int mouseX = Mouse.GetState().X;
                    int mouseY = Mouse.GetState().Y;
                    bool mouseClicked = (Mouse.GetState().LeftButton == ButtonState.Pressed);

                    if (Collides(mouseX, mouseY, RedPos) && mouseClicked)
                    {
                        if (Order[Index] == RedNum)
                        {
                            Index++;
                            Red = Color.Red;

                            SetTimer2();
                        }
                        else
                        {
                            Reset();
                        }
                    }

                    if (Collides(mouseX, mouseY, GreenPos) && mouseClicked)
                    {
                        if (Order[Index] == GreenNum)
                        {
                            Index++;
                            Green = Color.Green;

                            SetTimer2();
                        }
                        else
                        {
                            Reset();
                        }
                    }

                    if (Collides(mouseX, mouseY, PurplePos) && mouseClicked)
                    {
                        if (Order[Index] == PurpleNum)
                        {
                            Index++;
                            Purple = Color.DeepPink;

                            SetTimer2();
                        }
                        else
                        {
                            Reset();
                        }
                    }

                    if (Collides(mouseX, mouseY, BluePos) && mouseClicked)
                    {
                        if (Order[Index] == BlueNum)
                        {
                            Index++;
                            Blue = Color.Blue;

                            SetTimer2();
                        }
                        else
                        {
                            Reset();
                        }
                    }
                }

                if (Timer2 > 0)
                {
                    Timer2 -= (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                }

                if (Index == Ticks)
                {
                    int OldScore = Score;
                    int OldTicks = Ticks;

                    Reset();

                    Ticks = OldTicks + 1;
                    Score += OldScore + 5;
                }

                if (Time && !Think)
                {
                    Timer -= (float)gameTime.ElapsedGameTime.TotalMilliseconds;

                    if (Timer <= 0)
                    {
                        Time = false;
                        Think = true;
                        Timer = 2000;

                        Red = Color.DarkRed;
                        Blue = Color.DarkBlue;
                        Purple = Color.Purple;
                        Green = Color.DarkGreen;
                    }
                }
            }
            else
            {
                if (Keyboard.GetState().IsKeyDown(Keys.Enter))
                {
                    canRun = true;
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            spriteBatch.Begin();

            spriteBatch.Draw(Lit, RedPos, Red);
            spriteBatch.Draw(Lit, GreenPos, Green);
            spriteBatch.Draw(Lit, PurplePos, Purple);
            spriteBatch.Draw(Lit, BluePos, Blue);

            spriteBatch.DrawString(Font, "Score:" + Score, new Vector2(0, 0), Color.White);

            if (!canRun)
            {
                spriteBatch.DrawString(Font, "Press ENTER to start", new Vector2((GraphicsDevice.Viewport.Width / (Font.MeasureString("Press ENTER to start").X / 2)), 350), Color.White);
            }

            spriteBatch.End();
            base.Draw(gameTime);
        }

        private bool Collides(int x, int y, Vector2 box)
        {
            if (x >= box.X && x <= (box.X + Lit.Width) && y >= box.Y && y <= (box.Y + Lit.Height))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private T load<T>(String name)
        {
            return Content.Load<T>(name);
        }

        private void Reset()
        {
            Score = 0;
            RanTicks = 0;
            Ticks = 3;
            Index = 0;
            Order.Clear();
        }

        private void SetTimer2()
        {
            Timer = 500f;
            Time = true;
            Think = false;
            Timer2 = 100f;
        }
    }
}
