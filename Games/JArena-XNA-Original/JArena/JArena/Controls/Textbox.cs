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
    internal class Textbox : Control
    {
        internal String Text;
        internal long CharLimit;
        internal SpriteFont Font;

        internal event EventHandler onEnter;

        internal Textbox(String strlk, String textureKey, String font, Vector2 initialPosition, int charLimit, EventHandler onEnterHandler = null)
        {
            Data["strlk"] = strlk;
            Data["tkey"] = textureKey;
            Data["flag1"] = false; // Flag for the textbox being focused (Allowed to type)
            Position = initialPosition;
            dColor = Color.SlateGray;
            CharLimit = charLimit;
            onEnter = onEnterHandler;
            Font = Global.Fonts[font];
        }

        internal override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position, dColor);
            spriteBatch.DrawString(Font, Text, new Vector2(Position.X + 5, Position.Y + 3), Color.White);

            if ((bool)Data["flag1"])
            {
                float Offset = 0;

                if (Text.Length > 0)
                {
                    foreach (char c in Text)
                    {
                        Offset += Font.MeasureString(new String(new char[] { c })).X;
                    }

                    if (Text.Length == CharLimit)
                    {
                        Offset -= Font.MeasureString(new String(new char[] { Text[Text.Length - 1] })).X;
                    }

                    if (Offset < 0)
                    {
                        Offset = 0;
                    }
                }

                spriteBatch.DrawString(Font, "_", new Vector2(Position.X + 5 + Offset, Position.Y + (int)(Font.MeasureString("|").Y / 3)), Color.White);
            }
        }

        internal override void Load(GraphicsDevice g)
        {
            Content = DataManager.LoadData((String)Data["strlk"], (String)Data["tkey"]);
            Texture = Content[(String)Data["tkey"]].ToImage(g);
            Text = "";

            Data["timer"] = 150d;
            Data["timerReset"] = 150d;
        }

        internal override void Unload()
        {
            base.Unload();
        }

        internal override void Update(GameTime gameTime, KeyboardState keyboard, MouseState mouse)
        {
            if (MouseIsOver(mouse) && mouse.LeftButton == ButtonState.Pressed)
            {
                Data["flag1"] = true; // Allowed to type
                dColor = Color.White;
            }
            else if ((bool)Data["flag1"])
            {
                if (!MouseIsOver(mouse) && mouse.LeftButton == ButtonState.Pressed)
                {
                    Data["flag1"] = false;
                    dColor = Color.SlateGray;
                }
            }

            if ((double)Data["timer"] <= 0 && (bool)Data["flag1"])
            {
                Keys[] Pressed = keyboard.GetPressedKeys();

                foreach (Keys Key in Pressed)
                {
                    #region Else If's that Only sort out symbols
                    if (Key == Keys.Space)
                    {
                        if (Text.Length == CharLimit)
                        {
                            break;
                        }

                        Text += " ";
                        Data["timer"] = (double)Data["timerReset"];
                    }
                    else if (Key == Keys.Back)
                    {
                        if (Text.Length > 0)
                        {
                            Text = Text.Remove(Text.Length - 1);
                            Data["timer"] = 70d;
                        }
                    }
                    else if (Key == Keys.Enter)
                    {
                        if (onEnter != null)
                        {
                            onEnter(this, null);
                        }
                    }
                    else if (Key == Keys.OemQuestion)
                    {
                        if (Text.Length == CharLimit)
                        {
                            break;
                        }

                        Text += "?";
                        Data["timer"] = (double)Data["timerReset"];
                    }
                    else if (Key == Keys.OemComma)
                    {
                        if (Text.Length == CharLimit)
                        {
                            break;
                        }

                        Text += ",";
                        Data["timer"] = (double)Data["timerReset"];
                    }
                    else if (Key == Keys.OemPeriod)
                    {
                        if (Text.Length == CharLimit)
                        {
                            break;
                        }

                        Text += ".";
                        Data["timer"] = (double)Data["timerReset"];
                    }
                    else if (Key == Keys.OemTilde)
                    {
                        if (Text.Length == CharLimit)
                        {
                            break;
                        }

                        Text += "'";
                        Data["timer"] = (double)Data["timerReset"];
                    }
                    #endregion
                    else
                    {
                        if (Text.Length == CharLimit)
                        {
                            break;
                        }

                        String Add = Key.ToString();

                        if (Add.Length == 2 && Add.StartsWith("D"))
                        {
                            Add = new String(new char[] { Add[1] });
                        }

                        if (Add.Length > 1)
                        {
                            continue;
                        }

                        if (keyboard.IsKeyDown(Keys.LeftShift) || keyboard.IsKeyDown(Keys.RightShift))
                        {
                            Add = Add.ToUpper();
                        }
                        else
                        {
                            Add = Add.ToLower();
                        }

                        Text += Add;
                        Data["timer"] = (double)Data["timerReset"];
                    }
                }
            }
            else
            {
                Data["timer"] = ((double)Data["timer"] - gameTime.ElapsedGameTime.TotalMilliseconds);
            }
        }
    }
}
