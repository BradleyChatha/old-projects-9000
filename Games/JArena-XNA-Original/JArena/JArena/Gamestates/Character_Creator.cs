using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;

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
    internal class Character_Creator : Gamestate
    {
        int Points = 24;

        internal override void AddControls(GraphicsDevice g)
        {
            // Name box
            AddControl(new Textbox("ctrl_data", "textbox_blue_25char", "Textbox_Font2", new Vector2(30, 60), 24), "txt_Name", g);

            // Confirm Button
            AddControl(new Button("btn_data1", "button_gray_300x", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2) - (298 / 2)), 780), WriteCharacter), "btn_confirm", g);
            AddControl(new Lable("cn_14x", new Vector2((((Controls["btn_confirm"].Position.X + Controls["btn_confirm"].Texture.Width) / 2) - (Global.Fonts["cn_14x"].MeasureString("Confirm Character").X / 4)), 786), "Confirm Character", Color.White), "lbl_confirm", g);

            // STR
            AddControl(new Lable("cn_12x", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (Global.Fonts["cn_12x"].MeasureString("Strength").X / 2), 130), "Strength", Color.White), "lbl_str", g);
            AddControl(new ValueBox("valuebox_purple_230x", Global.Fonts["Textbox_Font2"], "3", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (232 / 2), 150), Color.White, Color.White), "valuebox_str", g);
            AddControl(new Button("btn_data1", "debug1_point_left", new Vector2(20, 150), Button_Handle), "btn_str_dec", g);
            AddControl(new Button("btn_data1", "debug1_point_right", new Vector2(360, 150), Button_Handle), "btn_str_inc", g);

            // INT
            AddControl(new Lable("cn_12x", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (Global.Fonts["cn_12x"].MeasureString("Intellect").X / 2), 230), "Intellect", Color.White), "lbl_int", g);
            AddControl(new ValueBox("valuebox_purple_230x", Global.Fonts["Textbox_Font2"], "3", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (232 / 2), 250), Color.White, Color.White), "valuebox_int", g);
            AddControl(new Button("btn_data1", "debug1_point_left", new Vector2(20, 250), Button_Handle), "btn_int_dec", g);
            AddControl(new Button("btn_data1", "debug1_point_right", new Vector2(360, 250), Button_Handle), "btn_int_inc", g);

            // DEX
            AddControl(new Lable("cn_12x", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (Global.Fonts["cn_12x"].MeasureString("Dexterity").X / 2), 330), "Dexterity", Color.White), "lbl_dex", g);
            AddControl(new ValueBox("valuebox_purple_230x", Global.Fonts["Textbox_Font2"], "2", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (232 / 2), 350), Color.White, Color.White), "valuebox_dex", g);
            AddControl(new Button("btn_data1", "debug1_point_left", new Vector2(20, 350), Button_Handle), "btn_dex_dec", g);
            AddControl(new Button("btn_data1", "debug1_point_right", new Vector2(360, 350), Button_Handle), "btn_dex_inc", g);

            // END
            AddControl(new Lable("cn_12x", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (Global.Fonts["cn_12x"].MeasureString("Endurance").X / 2), 430), "Endurance", Color.White), "lbl_end", g);
            AddControl(new ValueBox("valuebox_purple_230x", Global.Fonts["Textbox_Font2"], "5", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (232 / 2), 450), Color.White, Color.White), "valuebox_end", g);
            AddControl(new Button("btn_data1", "debug1_point_left", new Vector2(20, 450), Button_Handle), "btn_end_dec", g);
            AddControl(new Button("btn_data1", "debug1_point_right", new Vector2(360, 450), Button_Handle), "btn_end_inc", g);

            // LUK
            AddControl(new Lable("cn_12x", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (Global.Fonts["cn_12x"].MeasureString("Luck").X / 2), 530), "Luck", Color.White), "lbl_luk", g);
            AddControl(new ValueBox("valuebox_purple_230x", Global.Fonts["Textbox_Font2"], "1", new Vector2((30 + (Controls["txt_Name"].Texture.Width / 2)) - (232 / 2), 550), Color.White, Color.White), "valuebox_luk", g);
            AddControl(new Button("btn_data1", "debug1_point_left", new Vector2(20, 550), Button_Handle), "btn_luk_dec", g);
            AddControl(new Button("btn_data1", "debug1_point_right", new Vector2(360, 550), Button_Handle), "btn_luk_inc", g);
        }

        internal override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw((Texture2D)Data["img_Menu"], new Vector2(2, 10), Color.White);

            base.Draw(gameTime, spriteBatch);

            spriteBatch.DrawString(Global.Fonts["cn_14x"], "Points left: " + Points, new Vector2(40, 620), Color.White);
        }

        internal override int[] GetWindowSize()
        {
            return ia(1020, 860);
        }

        internal override void Load(GraphicsDevice g)
        {
            Content = DataManager.LoadData("gs_data", "gs_cc_menu");
            Data["img_Menu"] = Content["gs_cc_menu"].ToImage(g);
        }

        internal override void Unload()
        {
            base.Unload();
        }

        internal override void Update(GameTime gameTime, KeyboardState keyboard, MouseState mouse)
        {
            base.Update(gameTime, keyboard, mouse);
        }

        internal void WriteCharacter(object sender, EventArgs e)
        {
            DataManager.CCWriteCharacterData(Controls);
        }

        internal void Button_Handle(object sender, EventArgs e)
        {
            Control Sender = (Control)sender;

            if (Points == 0 && Sender.Name.EndsWith("inc"))
            {
                return;
            }

            if (Sender.Name.EndsWith("dec"))
            {
                if (CHelper.Get_Valuebox_Value(Controls["valuebox_" + Sender.Name.Split(new char[] { '_' })[1]]).Equals("0"))
                {
                    return;
                }
            }

            switch (Sender.Name)
            {
                case "btn_str_dec":
                    CHelper.Decrement_Valuebox_Value(Controls["valuebox_str"]);
                    Points++;
                    break;

                case "btn_str_inc":
                    CHelper.Increment_Valuebox_Value(Controls["valuebox_str"]);
                    Points--;
                    break;

                case "btn_int_dec":
                    CHelper.Decrement_Valuebox_Value(Controls["valuebox_int"]);
                    Points++;
                    break;

                case "btn_int_inc":
                    CHelper.Increment_Valuebox_Value(Controls["valuebox_int"]);
                    Points--;
                    break;

                case "btn_dex_dec":
                    CHelper.Decrement_Valuebox_Value(Controls["valuebox_dex"]);
                    Points++;
                    break;

                case "btn_dex_inc":
                    CHelper.Increment_Valuebox_Value(Controls["valuebox_dex"]);
                    Points--;
                    break;

                case "btn_end_dec":
                    CHelper.Decrement_Valuebox_Value(Controls["valuebox_end"]);
                    Points++;
                    break;

                case "btn_end_inc":
                    CHelper.Increment_Valuebox_Value(Controls["valuebox_end"]);
                    Points--;
                    break;

                case "btn_luk_dec":
                    CHelper.Decrement_Valuebox_Value(Controls["valuebox_luk"]);
                    Points++;
                    break;

                case "btn_luk_inc":
                    CHelper.Increment_Valuebox_Value(Controls["valuebox_luk"]);
                    Points--;
                    break;
            }
        }
    }
}
