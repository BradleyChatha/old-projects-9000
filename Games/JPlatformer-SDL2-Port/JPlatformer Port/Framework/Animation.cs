using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SdlDotNet.Core;
using SdlDotNet.Graphics;
using System.Drawing;

namespace JPlatformer_Port
{
    public class Animation
    {
        public Surface SpriteSheet;
        public int Width, Height, Frames, Interval;
        public int CurrentFrame = 0;
        public long Time;

        public Animation(Surface spriteSheet, int width, int height, int frames, int interval)
        {
            this.SpriteSheet = spriteSheet;
            this.Width = width;
            this.Height = height;
            this.Frames = frames - 1;
            this.Interval = interval;
            this.Time = interval;
        }

        public void Draw(Point position)
        {
            Program.VideoScreen.Blit(SpriteSheet, position, new Rectangle(Width * CurrentFrame, 0, Width, Height));

            if (Time < 0 && Interval != -1)
            {
                CurrentFrame++;

                if (CurrentFrame == (Frames + 1))
                {
                    CurrentFrame = 0;
                }

                Time = Interval;
            }
        }

        public void Update()
        {
            if (Interval != -1)
            {
                Time -= Util.GameTime.ElapsedMilliseconds;
            }
        }
    }
}
