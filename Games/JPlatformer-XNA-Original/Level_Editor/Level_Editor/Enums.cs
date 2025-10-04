using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace J_Platformer
{
    public enum TileType
    {
        Block, Killable, Key, Door, PickupGem, PickupPowerup, Shooter, Checkpoint, Toggleable
    }

    public class Powerups
    {
        public static int None = 0;
        public static int FeatherFall = 1;
        public static int High_Jump = 2;
        public static int Colorless = 3;
    }

    public class Direction
    {
        public static int Up = 0;
        public static int Right = 1;
        public static int Down = 2;
        public static int Left = 3;
    }
}
