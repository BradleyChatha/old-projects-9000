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
    public class Door : Tile
    {
        public bool Locked;
        public Color CID;

        public Door(Surface texture, Point position, Color cid)
        {
            this.CID = cid;
            this.Texture = texture;
            this.Position = position;
            this.Type = Tile_Type.Door;
            this.SetTint(CID);
            this.ID = 6;
            this.Locked = true;
        }

        public override void Update()
        {
        }

        public void SetCID(Color cid)
        {
            this.SetTint(cid);
            this.CID = cid;
        }

        public override void Draw()
        {
            if (Locked)
            {
                base.Draw();
            }
        }

        public override void DebugDraw()
        {
            base.DebugDraw();
            Util.DrawString("Locked = " + Locked, Game.DebugFont, new Point(Position.X, Position.Y - 120), Color.Violet);
        }

        public override Sprite2D Clone()
        {
            return new Door(this.Texture, this.Position, this.CID);
        }
    }
}
