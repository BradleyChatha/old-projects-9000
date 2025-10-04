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
    public class Shooter : Tile
    {
        public Shooter_Direction    Direction;
        public int                  ShootInterval = 500;
        public int                  Timer;
        private Animation           Animate;

        public Shooter(Surface texture, Point position, Shooter_Direction direction, int shootInterval = 200)
        {
            this.Texture = Util.TintSurface(texture, Color.White);
            this.Position = position;
            this.Type = Tile_Type.Shooter;
            this.ID = 4;
            this.Direction = direction;
            this.Animate = new Animation(Texture, Game.TileSize, Game.TileSize, 4, -1);
            this.ShootInterval = shootInterval;
            this.Timer = ShootInterval;
        }

        public override void Draw()
        {
            Animate.CurrentFrame = (int)Direction;
            Animate.Draw(Position);

            if (Game.Debug)
            {
                Util.DrawString("Timer = " + Timer, Game.DebugFont, new Point(Position.X, Position.Y + 30), Color.Violet);
            }
        }

        public override void DebugDraw()
        {
            base.DebugDraw();

            Util.DrawString("Timer = " + Timer, Game.DebugFont, new Point(5, 215), Color.Violet);
        }

        public override void Update()
        {
            Timer -= (int)Util.GameTime.ElapsedMilliseconds;

            if (Timer <= 0)
            {
                Timer = ShootInterval;
                Game.AddBullet(this);
            }
        }

        public override Sprite2D Clone()
        {
            return new Shooter(Texture, Position, Direction);
        }
    }
}
