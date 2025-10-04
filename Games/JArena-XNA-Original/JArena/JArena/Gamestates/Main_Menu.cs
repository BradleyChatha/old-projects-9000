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

using JArena.Controls;
using JArena.Data;

namespace JArena.Gamestates
{
    internal class Main_Menu : Gamestate
    {
        internal override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw((Texture2D)Data["back"], Vector2.Zero, Color.White);
            base.Draw(gameTime, spriteBatch);
        }

        internal override void AddControls(GraphicsDevice g)
        {
            AddControl(new Button("btn_data1", "button_gray_300x", new Vector2(((g.Viewport.Width / 2) - 148), 800), Debug_Button), "btn_debug", g);
            AddControl(new Lable("cn_14x", new Vector2((g.Viewport.Width / 2) - (Global.Fonts["cn_14x"].MeasureString("Debug GS").X / 2), 806), "Debug GS", Color.White), "btn_debug_text", g);

            AddControl(new Button("btn_data1", "button_gray_300x", new Vector2(((g.Viewport.Width / 2) - 148), 750), CC_Button), "btn_cc", g);
            AddControl(new Lable("cn_14x", new Vector2((g.Viewport.Width / 2) - (Global.Fonts["cn_14x"].MeasureString("Create Character").X / 2), 756), "Create Character", Color.White), "btn_cc_text", g);

            Can_Change = false;
        }

        internal override void Load(GraphicsDevice g)
        {
            Content = DataManager.LoadData("gs_data", "gs_mm_back");
            Data["back"] = Content["gs_mm_back"].ToImage(g);
        }

        internal override int[] GetWindowSize()
        {
            return ia(1020, 860);
        }

        internal override void Update(GameTime gameTime, KeyboardState keyboard, MouseState mouse)
        {
            base.Update(gameTime, keyboard, mouse);
        }

        internal override void Unload()
        {
            base.Unload();
        }

        internal void Debug_Button(object sender, EventArgs e)
        {
            this.Can_Change = true;
            Gamestate_Manager.Set_State(new Debug());
            Gamestate_Manager.RequestChange();
        }

        internal void CC_Button(object sender, EventArgs e)
        {
            this.Can_Change = true;
            Gamestate_Manager.Set_State(new Character_Creator());
            Gamestate_Manager.RequestChange();
        }
    }
}
