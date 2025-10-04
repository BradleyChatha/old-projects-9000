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

namespace JArena.Gamestates
{
    internal class Gamestate_Manager
    {
        internal static Gamestate State;
        internal static bool isRunning = false;

        internal static event EventHandler requestWindowChange;

        internal static void Set_State(Gamestate state)
        {
            if (State == null)
            {
                State = state;
                isRunning = false;
                return;
            }

            if (State.Can_Change)
            {
                State.Unload();
                State = state;
                isRunning = false;
            }
        }

        internal static void RequestChange()
        {
            requestWindowChange(null, null);
        }

        internal static void Start_State(GraphicsDevice g)
        {
            State.Load(g);
            State.AddControls(g);
            isRunning = true;
        }

        internal static void Update(GameTime gameTime)
        {
            if (isRunning)
            {
                State.Update(gameTime, Keyboard.GetState(), Mouse.GetState());
            }
        }

        internal static void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            if (isRunning)
            {
                State.Draw(gameTime, spriteBatch);
            }
        }

        internal static void Unload()
        {
            State.Unload();
            State = null;
        }

        internal static void SetWindowSize(ref GraphicsDeviceManager graphics)
        {
            int[] Data = State.GetWindowSize();
            graphics.PreferredBackBufferWidth = Data[0];
            graphics.PreferredBackBufferHeight = Data[1];
            graphics.ApplyChanges();
        }
    }
}
