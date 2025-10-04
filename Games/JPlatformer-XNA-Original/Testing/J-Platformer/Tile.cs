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

namespace J_Platformer
{
    class Tile
    {
        public Texture2D Texture;
        public Vector2 Position;
        public Color Color;
        public int ID;

        public bool shouldRender = true;
        public bool isSolid = false;

        public Tile()
        {
              
        }

        public Tile(Texture2D Texture, Vector2 Position, Color Color, int ID, bool isSolid)
        {
            this.Texture = Texture;
            this.Position = Position;
            this.Color = Color;
            this.ID = ID;
            this.isSolid = isSolid;
        }
    }
}
