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
    class Spike : Tile
    {
        public Spike(Surface texture, Point position)
        {
            this.Texture = texture;
            this.Position = position;
            this.Type = Tile_Type.Killer;
            this.SetTint(Color.Black);
            this.ID = 3;
        }

        public override void Draw()
        {
            base.Draw();
        }

        public override void Update()
        {
            if (this.Intersects(Game.Player))
            {
                Game.ResetPlayerPos();
            }
        }

        public override Sprite2D Clone()
        {
            return new Spike(Texture, Position);
        }
    }
}
