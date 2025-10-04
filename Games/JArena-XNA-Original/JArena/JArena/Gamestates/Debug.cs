using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

using JArena.Controls;
using JArena.Data;

namespace JArena.Gamestates
{
    internal class Debug : Gamestate
    {
        internal override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw((Texture2D)Data["t2d_Background"], Vector2.Zero, Color.White);

            base.Draw(gameTime, spriteBatch);
        }

        internal override void Update(GameTime gameTime, KeyboardState keyboard, MouseState mouse)
        {
            base.Update(gameTime, keyboard, mouse);
        }

        internal override void Load(GraphicsDevice g)
        {
            Content = DataManager.LoadData("gs_debug", "background", "debug_text_1");
            Data["t2d_Background"] = Content["background"].ToImage(g);
        }

        internal override void AddControls(GraphicsDevice g)
        {
            AddControl(new Button("btn_data1", "debug1_point_left", new Vector2(200, 50), DebugButtonHandler), "btn_Debug1", g);
            AddControl(new Textbox("ctrl_data", "textbox_gray_30char", "Textbox_Font1", new Vector2(200, 150), 30, DebugTextboxHandler), "txt_Debug1", g);
            AddControl(new Lable("cn_14x", new Vector2(200, 200), Content["debug_text_1"].ToString(), Color.White), "lbl_Debug1", g);

            AddControl(new Button("btn_data1", "debug1_point_left", new Vector2(200, 350), IncrDecr), "btn_Decr", g);
            AddControl(new Button("btn_data1", "debug1_point_right", new Vector2(800, 350), IncrDecr), "btn_Incr", g);
            AddControl(new ValueBox("textbox_gray_30char", Global.Fonts["cn_14x"], "0", new Vector2(300, 400), Color.White, Color.White), "txt_Value", g); 
        }

        internal override void Unload()
        {


            base.Unload();
        }

        internal override int[] GetWindowSize()
        {
            return ia(860, 860);
        }

        internal void DebugButtonHandler(object sender, EventArgs args)
        {
            File.WriteAllText("Debug_Check_1", "");
        }

        internal void DebugTextboxHandler(object sender, EventArgs args)
        {
            ((Lable)Controls["lbl_Debug1"]).Text = ((Textbox)sender).Text;
        }

        internal void IncrDecr(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;

            if (Btn.Data["tkey"].ToString().Equals("debug1_point_right"))
            {
                ((ValueBox)Controls["txt_Value"]).Value = Convert.ToString(Convert.ToInt32(((ValueBox)Controls["txt_Value"]).Value) + 1);
            }
            else
            {
                ((ValueBox)Controls["txt_Value"]).Value = Convert.ToString(Convert.ToInt32(((ValueBox)Controls["txt_Value"]).Value) - 1);
            }
        }
    }
}
