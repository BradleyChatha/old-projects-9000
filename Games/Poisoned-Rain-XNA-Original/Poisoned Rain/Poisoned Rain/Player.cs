using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Poisoned_Rain
{
    class Player
    {
        Texture2D texture;
        Vector2 position;
        Color color;

        public float Speed = 4f;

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

        public Color Color
        {
            private get { return color; }
            set { color = value; }
        }
        #endregion

        public void Initialize(Texture2D Texture, Vector2 Position)
        {
            this.Texture = Texture;
            this.Position = Position;
            Color = Color.White;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position, Color);
        }

        public void Update(GameTime gameTime, GraphicsDevice device)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Left) && position.X >= 0)
                position.X -= Speed;

            if (Keyboard.GetState().IsKeyDown(Keys.Right) && position.X <= device.Viewport.Width - Texture.Width)
                position.X += Speed;
        }
    }
}
