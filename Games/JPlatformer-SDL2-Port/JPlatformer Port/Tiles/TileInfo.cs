using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JPlatformer_Port
{
    public enum Tile_Type
    {
        Solid,
        Start,
        End,
        Shooter,
        Killer,
        Key,
        Door,
        Checkpoint
    }

    public enum Shooter_Direction : int
    {
        Up = 0,
        Left = 1,
        Right = 2,
        Down = 3
    }

    public class TileInfo
    {
        static Dictionary<int, Tile> Tiles = new Dictionary<int, Tile>();

        public static void RegisterTile(Tile tile, int id)
        {
            Tiles[id] = tile;
        }

        public static Tile GetTile(int id)
        {
            return Tiles[id];
        }
    }
}
