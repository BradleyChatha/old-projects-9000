using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SdlDotNet.Core;
using SdlDotNet.Input;
using Graphics = SdlDotNet.Graphics;
using System.Drawing;
using T = System.Timers;

namespace Poison_Rain_port
{
    public class Game
    {
        static Player       Player;
        static Sprite2D     Background;
        static bool         Playing;
        static T.Timer      Timer;
        static int          RainCount = 1;
        static Graphics.Font Debug;

        static Graphics.Surface RainTexture;

        volatile static List<Rain> RainDrops = new List<Rain>();

        public static void Init()
        {
            Debug = new Graphics.Font("Arial.ttf", 24);
            Player = new Player(Util.LoadImage("Sprites//Player.png"), Debug);
            Background = new Sprite2D(Util.LoadImage("Backgrounds//Background.png"), Point.Empty);
            RainTexture = Util.LoadImage("Sprites//Rain.png");
            Playing = true;

            Timer = new T.Timer(2000);
            Timer.AutoReset = true;
            Timer.Elapsed += Timer_Elapsed;
            Timer.Start();
        }

        static void Timer_Elapsed(object sender, T.ElapsedEventArgs e)
        {
            if (!Playing)
            {
                Timer.Stop();
            }

            Random Rand = new Random();

            for (int i = 0; i < RainCount; i++)
            {
                RainDrops.Add(new Rain(RainTexture, new Point((Rand.Next(0, Program.VideoScreen.Width - RainTexture.Width)), (0 - RainTexture.Height))));
            }

            RainCount++;

            Console.WriteLine("Rain Count: {0} | Rain Drops: {1} | [0] X: {2} | [0] Y: {3}", RainCount, RainDrops.ToArray().Length, RainDrops[0].Sprite.Position.X, RainDrops[0].Sprite.Position.Y);
        }

        public static void Draw()
        {
            Util.Draw(Background);
            Player.Draw();
            Util.DrawString("Score: " + RainCount, Debug, new Point(5, 5), Color.White);

            foreach (Rain r in RainDrops)
            {
                r.Draw();
            }

            if (!Playing)
            {
                Point Temp = Debug.MeasureString("Congraturations!!! You Died! Press ESC to close or R to restart.");
                Util.DrawString("Congraturations!!! You Died! Press ESC to close or R to restart.", Debug, new Point((Program.VideoScreen.Width / 2) - (Temp.X / 2), (Program.VideoScreen.Height / 2) - (Temp.Y / 2)), Color.White);
            }
        }

        public static void Update()
        {
            if (Keyboard.IsKeyPressed(Key.Escape))
            {
                Events.QuitApplication();
            }

            if (Keyboard.IsKeyPressed(Key.R))
            {
                Player = new Player(Util.LoadImage("Sprites//Player.png"), Debug);
                Timer.Stop();
                Timer.Start();
                RainDrops.Clear();
                RainCount = 1;
                Playing = true;
            }

            if (Keyboard.IsKeyPressed(Key.Tab))
            {
                Console.WriteLine("S:{0} | MS:{1} | T:{2}", Util.GameTime.ElapsedMilliseconds / 1000, Util.GameTime.ElapsedMilliseconds, Util.GameTime.ElapsedTicks);
            }

            if (Playing)
            {
                Player.Update();

                for (int i = 0; i < RainDrops.ToArray().Length; i++)
                {
                    if (RainDrops[i].Sprite.Intersects(Player.Sprite) && !Player.Inv && RainDrops[i].Sprite.Position.Y < (Player.Sprite.Position.Y + 10))
                    {
                        Playing = false;
                        Timer.Stop();
                    }

                    if (RainDrops[i].Sprite.Position.Y >= Program.VideoScreen.Height)
                    {
                        RainDrops.RemoveAt(i);
                    }

                    RainDrops[i].Update();
                }
            }
        }
    }
}
