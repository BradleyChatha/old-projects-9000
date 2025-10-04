using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SdlDotNet.Core;
using SdlDotNet.Graphics;
using SdlDotNet.Input;
using System.Drawing;

namespace Poison_Rain_port
{
    class Player
    {
        public Sprite2D Sprite;
        public int      Speed = 4;
        public bool     CanInv = true;
        public bool     Inv = false;
        public long     InvTimer = 3000;
        public SdlDotNet.Graphics.Font Debug;

        public Player(Surface texture, SdlDotNet.Graphics.Font debug)
        {
            this.Sprite = new Sprite2D(texture, Point.Empty);
            this.Sprite.Position = Util.CenterInScreen(Sprite);
            this.Sprite.Position.Y = (Program.VideoScreen.Height - 70);
            this.Debug = debug;
        }

        void Time_Elapsed()
        {
            Inv = false;

            Sprite.Texture.Lock();
            Sprite.Texture.ReplaceColor(Color.FromArgb(127, 124, 0), Color.FromArgb(80, 78, 78));
            Sprite.Texture.Unlock();
        }

        public void Draw()
        {
            Util.Draw(Sprite, Color.DarkCyan);

            if (Inv)
            {
                Util.DrawString("Inv:" + ((double)((double)InvTimer / (double)1000)), Debug, new Point((Program.VideoScreen.Width - Debug.MeasureString("Inv:" + (double)((double)InvTimer / (double)1000)).X) - 20, 5), Color.White);
            }
        }

        public void Update()
        {
            if (!CanInv && Inv)
            {
                InvTimer -= Util.GameTime.ElapsedMilliseconds;

                if (InvTimer < 0)
                {
                    Time_Elapsed();
                }
            }

            if (Keyboard.IsKeyPressed(Key.LeftArrow) && Sprite.Position.X > 0)
            {
                Sprite.Position.X -= Speed;
            }

            if (Keyboard.IsKeyPressed(Key.RightArrow) && (Sprite.Position.X + Sprite.Texture.Width) < Program.VideoScreen.Width)
            {
                Sprite.Position.X += Speed;
            }

            if (Keyboard.IsKeyPressed(Key.Space) && CanInv)
            {
                CanInv = false;
                Inv = true;

                Sprite.Texture.Lock();
                Sprite.Texture.ReplaceColor(Color.FromArgb(80, 78, 78), Color.FromArgb(127, 124, 0));
                Sprite.Texture.Unlock();
            }

            if (Sprite.Position.X < 0)
            {
                Sprite.Position.X = 0;
            }

            if ((Sprite.Position.X + Sprite.Texture.Width) > Program.VideoScreen.Width)
            {
                Sprite.Position.X = (Program.VideoScreen.Width - Sprite.Texture.Width);
            }
        }
    }
}
