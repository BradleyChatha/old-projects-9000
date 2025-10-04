using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;

using Core = SdlDotNet.Core;
using Graphics = SdlDotNet.Graphics;
using SdlDotNet.Input;
using System.Drawing;

namespace JPlatformer_Port
{
    class Program
    {
        public static Graphics.Surface VideoScreen;

        static void Main(string[] args)
        {
            try
            {
                System.Environment.SetEnvironmentVariable("SDL_VIDEODRIVER", "directx");
                VideoScreen = Graphics.Video.SetVideoMode(1248, 800, 32, false, false, false, true);

                Game.Init();

                Core.Events.Fps = 60;

                Core.Events.Quit += Window_Hooks.OnApplicationExit;
                Core.Events.Tick += Window_Hooks.OnTick;
                Core.Events.Run();
            }
            catch (Exception e)
            {
                File.WriteAllText("Error.txt", e.Message + "\n" + e.Source + "\n" + e.StackTrace);
            }
        }


    }
}
