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
    public class Bullet : Entity2D
    {   
        public Animation            Animate;
        public Shooter_Direction    Direction;
        public int                  Speed = 3;

        public Bullet(Surface texture, Point position, Shooter_Direction direction)
        {
            this.Texture = texture;
            this.Animate = new Animation(texture, 16, 16, 4, -1);
            this.Position = position;
            this.Direction = direction;
        }

        public override void Draw()
        {
            Animate.CurrentFrame = (int)Direction;
            Animate.Draw(Position);
        }

        public override void Update()
        {
            if (new Rectangle(Position, new Size(16, 16)).IntersectsWith(new Rectangle(Game.Player.Position, Game.Player.Texture.Size)))
            {
                Game.ResetPlayerPos();
            }

            switch (Direction)
            {
                case Shooter_Direction.Up:
                    this.Position.Y -= Speed;
                    break;

                case Shooter_Direction.Left:
                    this.Position.X -= Speed;
                    break;

                case Shooter_Direction.Right:
                    this.Position.X += Speed;
                    break;

                case Shooter_Direction.Down:
                    this.Position.Y += Speed;
                    break;
            }
        }

        public override Sprite2D Clone()
        {
            throw new NotImplementedException();
        }
    }
}
