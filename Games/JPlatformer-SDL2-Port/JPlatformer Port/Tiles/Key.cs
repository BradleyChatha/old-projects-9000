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
    public class tKey : Tile
    {
        public bool     Locked;
        public Color    CID;

        public tKey(Surface texture, Point position, Color cid)
        {
            this.CID = cid;
            this.Texture = texture;
            this.Position = position;
            this.Type = Tile_Type.Key;
            this.SetTint(CID);
            this.ID = 5;
            this.Locked = true;
        }

        public override void Update()
        {
            if (Locked)
            {
                if (Game.Player.InCell(this.Position.X / Game.TileSize, this.Position.Y / Game.TileSize))
                {
                    Game.OpenDoors(this);
                    this.Locked = false;
                }
            }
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
            return new tKey(this.Texture, this.Position, this.CID);
        }
    }
}
