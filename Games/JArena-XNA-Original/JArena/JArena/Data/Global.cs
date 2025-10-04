using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Reflection;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace JArena.Data
{
    internal class Global
    {
        internal static String Resource_Folder = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + "//res";
        internal static String Data_Folder = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + "//dat";
        internal static String Save_Folder = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + "//sav";

        internal static uint Version = 0;

        internal static Dictionary<String, SpriteFont> Fonts = new Dictionary<String, SpriteFont>();
    }
}
