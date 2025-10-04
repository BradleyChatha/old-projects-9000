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
    public abstract class Sprite2D
    {
        public Surface Texture;
        public Point Position;

        public abstract Sprite2D Clone();
    }
}
