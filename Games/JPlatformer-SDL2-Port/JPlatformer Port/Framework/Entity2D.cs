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
    public abstract class Entity2D : Sprite2D
    {
        protected bool UseTint = false;
        protected Surface TintedSurface;

        public virtual void Draw()
        {
            if (UseTint)
            {
                Program.VideoScreen.Blit(TintedSurface, Position);
            }
            else
            {
                Util.Draw(this);
            }
        }

        public abstract void Update();

        protected void SetTint(Color tint)
        {
            if (tint == Color.White)
            {
                UseTint = false;
            }
            else
            {
                UseTint = true;
                TintedSurface = Util.TintSurface(Texture, tint);
            }
        }
    }
}
