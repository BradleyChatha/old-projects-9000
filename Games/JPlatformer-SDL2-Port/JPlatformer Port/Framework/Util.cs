using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

using SdlDotNet.Core;
using SdlDotNet.Input;
using SdlDotNet.Graphics;
using System.Drawing;

namespace JPlatformer_Port
{
    static class Util
    {
        public static Stopwatch GameTime = new Stopwatch();

        public static Surface LoadImage(String path)
        {
            Surface toReturn;

            toReturn = new Surface(path).Convert(Program.VideoScreen, true, true);
            toReturn.Transparent = true;
            toReturn.TransparentColor = Color.FromArgb(255, 0, 255);
            toReturn.AlphaBlending = true;
            toReturn.Alpha = 255;

            return toReturn;
        }

        public static void Draw(Sprite2D sprite)
        {
            Program.VideoScreen.Blit(sprite.Texture, sprite.Position);
        }

        public static void Draw(Sprite2D sprite, Color tint)
        {
            Program.VideoScreen.Blit(TintSurface(sprite.Texture, tint), sprite.Position);
        }

        public static void DrawString(String text, SdlDotNet.Graphics.Font font, Point position, Color color)
        {
            Surface Temp = font.Render(text, color, true);
            Program.VideoScreen.Blit(Temp, position);
        }

        public static Point CenterInImage(Sprite2D toCenter, Sprite2D image)
        {
            return new Point((image.Texture.Width / 2) - (toCenter.Texture.Width / 2), (image.Texture.Height / 2) - (toCenter.Texture.Height / 2));
        }

        public static Point CenterInScreen(Sprite2D sprite)
        {
            return new Point((Program.VideoScreen.Width / 2) - (sprite.Texture.Width / 2), (Program.VideoScreen.Height / 2) - (sprite.Texture.Height / 2));
        }

        public static Point CenterInScreen(SdlDotNet.Graphics.Font font, String text)
        {
            Surface sprite = font.Render(text, Color.White);

            return new Point((Program.VideoScreen.Width / 2) - (sprite.Width / 2), (Program.VideoScreen.Height / 2) - (sprite.Height / 2));
        }

        public static Point GetScreenCenter()
        {
            return new Point(Program.VideoScreen.Width / 2, Program.VideoScreen.Height / 2);
        }

        public static bool Intersects(this Sprite2D sprite, Sprite2D intersect)
        {
            return (new Rectangle(sprite.Position.X, sprite.Position.Y, sprite.Texture.Width, sprite.Texture.Height).IntersectsWith(new Rectangle(intersect.Position.X, intersect.Position.Y, intersect.Texture.Width, intersect.Texture.Height)));
        }

        public static Point MeasureString(this SdlDotNet.Graphics.Font font, String text)
        {
            Surface Temp = font.Render(text, Color.Wheat);

            return new Point(Temp.Width, Temp.Height);
        }

        public static Surface TintSurface(Surface toTint, Color tint)
        {
            if (tint == Color.White)
            {
                return toTint;
            }

            Color[,] Colors = toTint.GetColors(new Rectangle(0, 0, toTint.Width, toTint.Height));
            Surface toReturn = (Surface)toTint.Clone();

            for (int j = 0; j < Colors.GetLength(0); j++)
            {
                for (int i = 0; i < Colors.GetLength(1); i++)
                {
                    Color c = Colors[j, i];

                    if (c == Color.FromArgb(255, 0, 255))
                    {
                        continue;
                    }

                    Colors[j, i] = Color.FromArgb(c.R * tint.R / 255, c.G * tint.G / 255, c.B * tint.B / 255);
                }
            }

            toReturn.SetPixels(new Point(0, 0), Colors);
            toReturn.Transparent = true;
            toReturn.TransparentColor = Color.FromArgb(255, 0, 255);
            toReturn.AlphaBlending = true;
            toReturn.Alpha = 255;
            return toReturn;
        }
    }
}
