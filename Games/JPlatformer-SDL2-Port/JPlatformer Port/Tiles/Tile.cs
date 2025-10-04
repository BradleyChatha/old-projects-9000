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
    public abstract class Tile : Entity2D
    {
        public Tile_Type    Type;
        public int          ID;
        public bool         Active = true;

        public Rectangle TopBox;
        public Rectangle BotBox;
        public Rectangle LeftBox;
        public Rectangle RightBox;

        protected void SetBoxes()
        {
        }

        public Point GetPoint()
        {
            return new Point(this.Position.X / Game.TileSize, this.Position.Y / Game.TileSize);
        }

        public virtual void DebugDraw()
        {
            Util.DrawString("FullX:" + Position.X + " FullY:" + Position.Y, Game.DebugFont, new Point(Position.X, Position.Y - 80), Color.Violet);
            Util.DrawString("CellX:" + (Position.X / Game.TileSize) + " CellY:" + (Position.Y / Game.TileSize), Game.DebugFont, new Point(Position.X, Position.Y - 40), Color.Violet);
        }
    }
}
