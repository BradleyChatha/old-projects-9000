using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SdlDotNet.Core;
using SdlDotNet.Graphics;
using System.Drawing;

namespace Poison_Rain_port
{
    public class Sprite2D
    {
        public Surface Texture;
        public Point Position;

        public Sprite2D(Surface texture, Point position)
        {
            this.Texture = texture;
            this.Position = position;
        }

        public Sprite2D Clone()
        {
            return new Sprite2D((Surface)this.Texture.Clone(), new Point(Position.X, Position.Y));
        }
    }
}
