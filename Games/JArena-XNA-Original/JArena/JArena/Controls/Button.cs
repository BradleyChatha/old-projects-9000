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
    internal class Button : Control
    {
        internal event EventHandler onClick;

        internal Button(String strlk, String textureKey, Vector2 initialPosition, EventHandler onClickHandler)
        {
            Data["strlk"] = strlk;
            Data["tkey"] = textureKey;
            Data["flag1"] = false; // Flag for the button being pressed
            Position = initialPosition;
            dColor = Color.SlateGray;
            onClick = onClickHandler;
        }

        internal override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position, dColor);
        }

        internal override void Load(GraphicsDevice g)
        {
            Content = DataManager.LoadData((String)Data["strlk"], (String)Data["tkey"]);
            Texture = Content[(String)Data["tkey"]].ToImage(g);
        }

        internal override void Unload()
        {
            onClick = null;
            base.Unload();
        }

        internal override void Update(GameTime gameTime, KeyboardState keyboard, MouseState mouse)
        {
            if (MouseIsOver(mouse))
            {
                dColor = Color.White;
            }
            else
            {
                dColor = Color.SlateGray;
            }

            if (MouseIsOver(mouse) && mouse.LeftButton == ButtonState.Pressed)
            {
                dColor = Color.SlateGray;
                Data["flag1"] = true;
            }

            if (MouseIsOver(mouse) && mouse.LeftButton == ButtonState.Released && (bool)Data["flag1"])
            {
                Data["flag1"] = false;
                onClick(this, null);
            }
        }
    }
}
