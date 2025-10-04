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
    internal class ValueBox : Control
    {
        internal String Value;

        internal ValueBox(String boxTexture, SpriteFont font, String value, Vector2 position, Color color, Color textColor)
        {
            Data["t2d_box"] = boxTexture;
            Data["sft_font"] = font;
            Data["text_color"] = textColor;
            Value = value;
            Position = position;
            dColor = color;
        }

        internal override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position, dColor);
            spriteBatch.DrawString((SpriteFont)Data["sft_font"], Value, new Vector2(((Position.X + Texture.Width) - (Texture.Width / 2) - (((SpriteFont)Data["sft_font"]).MeasureString(Value).X / 2)), Position.Y + 3), (Color)Data["text_color"]);
        }

        internal override void Load(GraphicsDevice g)
        {
            Content = DataManager.LoadData("ctrl_data", (String)Data["t2d_box"]);
            Texture = Content[Data["t2d_box"].ToString()].ToImage(g);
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
