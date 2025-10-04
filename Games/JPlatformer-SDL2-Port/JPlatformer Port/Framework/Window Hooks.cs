using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

using Core = SdlDotNet.Core;
using Graphics = SdlDotNet.Graphics;
using SdlDotNet.Input;
using System.Drawing;

namespace JPlatformer_Port
{
    class Window_Hooks
    {
        public static void OnApplicationExit(object sender, Core.QuitEventArgs args)
        {
            Core.Events.QuitApplication();
        }

        public static void OnTick(object sender, Core.TickEventArgs e)
        {
            Util.GameTime.Start();

            Program.VideoScreen.Fill(Color.AliceBlue);

            Game.Update();
            Game.Draw();

            Program.VideoScreen.Update();

            Util.GameTime.Restart();
        }
    }
}
