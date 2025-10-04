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
    internal class CHelper
    {
        public static void Set_Textbox_Data(Control textbox, String data)
        {
            ((Textbox)textbox).Text = data;
        }

        public static String Get_Valuebox_Value(Control valuebox)
        {
            return ((ValueBox)valuebox).Value;
        }

        public static void Increment_Valuebox_Value(Control valuebox, int amount = 1)
        {
            ((ValueBox)valuebox).Value = Convert.ToString(Convert.ToInt32((Convert.ToInt32(((ValueBox)valuebox).Value) + amount)));
        }

        public static String Get_Textbox_Value(Control textbox)
        {
            return ((Textbox)textbox).Text;
        }

        public static void Decrement_Valuebox_Value(Control valuebox, int amount = 1, bool allowedNegative = true)
        {
            if (Convert.ToInt32(((ValueBox)valuebox).Value) <= 0)
            {
                return;
            }

            ((ValueBox)valuebox).Value = Convert.ToString(Convert.ToInt32((Convert.ToInt32(((ValueBox)valuebox).Value) - amount)));
        }
    }
}
