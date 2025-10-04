using System;
using System.IO;
using Microsoft.Xna.Framework.Content;

namespace J_Platformer
{
#if WINDOWS || XBOX
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            try
            {
                using (Main game = new Main())
                {
                    game.Run();
                }
            }
            catch (ContentLoadException ex)
            {
                File.WriteAllLines("Content_Load_Error.txt", new String[] { ex.Message, ex.StackTrace, ex.InnerException.Message, ex.InnerException.StackTrace });
            }
            catch (Exception ex)
            {
                File.WriteAllText("Error.txt", ex.Message + ex.StackTrace);
            }
        }
    }
#endif
}

