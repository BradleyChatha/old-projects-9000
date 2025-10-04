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

using J_Platformer;

namespace Level_Editor
{
    class Tile
    {
        public Texture2D Texture;
        public Vector2 Position;
        public Color Color;
        public TileType Type;
        public int ID;
        public int Timer = 0;
        public int lever_X = 0;
        public int lever_Y = 0;

        public Tile()
        {
              
        }

        public Tile(Texture2D Texture, Vector2 Position, Color Color, int ID, TileType Type)
        {
            this.Texture = Texture;
            this.Position = Position;
            this.Color = Color;
            this.ID = ID;
            this.Type = Type;
        }
    }
}
