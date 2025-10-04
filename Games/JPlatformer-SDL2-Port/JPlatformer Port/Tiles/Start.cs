using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SdlDotNet.Core;
using SdlDotNet.Input;
using SdlDotNet.Graphics;
using System.Drawing;

namespace JPlatformer_Port
{
    public class Start : Tile
    {
        public Start(Surface texture, Point position)
        {
            this.Texture = texture;
            this.Position = position;
            this.Type = Tile_Type.Start;
            this.SetTint(Color.Red);
            this.ID = 1;
        }

        public override void Draw()
        {
            base.Draw();
        }

        public override void Update()
        {

        }

        public override Sprite2D Clone()
        {
            return new Start(Texture, Position);
        }
    }
}
