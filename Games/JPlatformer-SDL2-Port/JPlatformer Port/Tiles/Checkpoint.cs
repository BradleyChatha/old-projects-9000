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
    public class Checkpoint : Tile
    {
        public bool ActiveCheckpoint = false;

        public Checkpoint(Surface texture, Point position)
        {
            this.Texture = texture;
            this.Position = position;
            this.Type = Tile_Type.Checkpoint;
            this.SetTint(Color.DarkMagenta);
            this.ID = 7;
        }

        public Checkpoint(Surface texture, Point position, bool active)
        {
            this.Texture = texture;
            this.Position = position;
            this.Type = Tile_Type.Checkpoint;
            this.SetTint(Color.DarkMagenta);
            this.ID = 7;
            this.ActiveCheckpoint = active;
        }

        public override void Draw()
        {
            base.Draw();
        }

        public override void Update()
        {
            if (!ActiveCheckpoint)
            {
                if (Game.Player.InCell(this.GetPoint().X, this.GetPoint().Y))
                {
                    ActiveCheckpoint = true;
                    Game.StartTile = this;
                    TileInteraction.EventLog.Clear();
                    this.SetTint(Color.Pink);
                }
            }
        }

        public override Sprite2D Clone()
        {
            return new Checkpoint(this.Texture, this.Position, this.ActiveCheckpoint);
        }
    }
}
