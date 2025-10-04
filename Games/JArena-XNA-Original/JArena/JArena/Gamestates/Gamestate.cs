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
    internal abstract class Gamestate
    {
        internal bool Can_Change = true;
        internal Dictionary<String, Control> Controls = new Dictionary<String, Control>();
        internal Dictionary<String, Data.Data> Content = new Dictionary<String, Data.Data>();
        internal Dictionary<String, object> Data = new Dictionary<String, object>();

        internal abstract void Load(GraphicsDevice g);
        internal abstract void AddControls(GraphicsDevice g);
        internal abstract int[] GetWindowSize();

        internal virtual void Update(GameTime gameTime, KeyboardState keyboard, MouseState mouse)
        {
            foreach (Control c in Controls.Values)
            {
                c.Update(gameTime, keyboard, mouse);
            }
        }

        internal virtual void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            foreach (Control c in Controls.Values)
            {
                c.Draw(gameTime, spriteBatch);
            }
        }

        internal virtual void Unload()
        {
            Content.Clear();
            Content = null;
            Data.Clear();
            Data = null;

            foreach (String s in Controls.Keys)
            {
                Controls[s].Unload();
            }
        }

        protected int[] ia(int a, int b)
        {
            return new int[] { a, b };
        }

        protected void AddControl(Control c, String name, GraphicsDevice g)
        {
            c.Load(g);
            c.Name = name;
            Controls.Add(name, c);
        }
    }
}
