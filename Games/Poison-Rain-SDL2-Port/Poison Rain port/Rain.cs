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
    class Rain
    {
        public Sprite2D Sprite;
        public int      Speed = 3;

        public Rain(Surface texture, Point position)
        {
            Sprite = new Sprite2D(texture, position);
        }

        public void Draw()
        {
            Util.Draw(Sprite);
        }

        public void Update()
        {
            Sprite.Position.Y += Speed;
        }
    }
}
