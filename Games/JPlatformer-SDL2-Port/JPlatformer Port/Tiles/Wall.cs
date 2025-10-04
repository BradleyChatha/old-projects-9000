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
    public class Wall : Tile
    {
        public Wall(Surface texture, Point position)
        {
            this.Texture = texture;
            this.Position = position;
            this.Type = Tile_Type.Solid;
            this.SetTint(Color.Black);
            this.ID = 0;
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
            return new Wall(Texture, Position);
        }
    }
}
