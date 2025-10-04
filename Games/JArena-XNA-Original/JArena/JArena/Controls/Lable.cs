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

using JArena.Gamestates;
using JArena.Data;

namespace JArena.Controls
{
    internal class Lable : Control
    {
        internal String Text;

        public Lable(String Font, Vector2 Position, String Text, Color Color)
        {
            Data["font"] = Global.Fonts[Font];
            this.Position = Position;
            this.Text = Text;
            this.dColor = Color;
        }

        internal override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString((SpriteFont)Data["font"], Text, Position, dColor);
        }

        internal override void Load(GraphicsDevice g)
        {
            
        }

        internal override void Unload()
        {
            base.Unload();
        }

        internal override void Update(GameTime gameTime, KeyboardState keyboard, MouseState mouse)
        {
            
        }
    }
}
