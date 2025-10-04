using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace JArena.Controls
{
    internal abstract class Control
    {
        internal Dictionary<String, object> Data = new Dictionary<String, object>();
        internal Dictionary<String, Data.Data> Content = new Dictionary<String, Data.Data>();
        internal Texture2D Texture;
        internal Vector2 Position;
        internal Color dColor;
        internal String Name;

        internal abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);
        internal abstract void Update(GameTime gameTime, KeyboardState keyboard, MouseState mouse);
        internal abstract void Load(GraphicsDevice g);

        internal virtual void Unload()
        {
            Data.Clear();
            Data = null;
            Texture = null;
            Position = Vector2.Zero;
            dColor = new Color(0, 0, 0);
        }

        protected bool MouseIsOver(MouseState mouse)
        {
            try
            {
                if ((mouse.X >= Position.X && mouse.X <= (Position.X + Texture.Width)) && (mouse.Y >= Position.Y && mouse.Y <= (Position.Y + Texture.Height)))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (NullReferenceException e)
            {
                return false;
            }
        }
    }
}
