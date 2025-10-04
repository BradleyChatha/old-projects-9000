using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Poisoned_Rain
{
    class Rain
    {
        Texture2D texture;
        Vector2 position;
        GraphicsDevice device;

        #region Get Sets
        public Texture2D Texture
        {
            get { return texture; }
            set { texture = value; }
        }

        public Vector2 Position
        {
            get { return position; }
            set { position = value; }
        }

        public GraphicsDevice Device
        {
            private get { return device; }
            set { device = value; }
        }
        #endregion

        public float Speed = 2f;
        public bool Alive = true;

        public void Initialize(Texture2D Texture, Vector2 Position, GraphicsDevice Device)
        {
            this.Texture = Texture;
            this.Position = Position;
            this.Device = Device;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position, Color.White);
        }

        public void Update(GameTime gameTime)
        {
            position.Y += Speed;

            if (Position.Y > Device.Viewport.Height)
                Alive = false;
        }
    }
}
