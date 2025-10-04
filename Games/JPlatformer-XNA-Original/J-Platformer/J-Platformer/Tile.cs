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
    public class Tile
    {
        public Texture2D Texture;
        public Vector2 Position;
        public Color Color;
        public int ID;

        public bool shouldRender = true;
        public bool isSolid = false;
        public bool Enabled = true;
        public bool canToggle = true;
        public bool setAsDisabled = true;
        public bool startTimer = false;

        public TileType Type;
        public int Power;

        public int GemScore = 0;
        public int DoorKeyID = 0;
        public int ProjDirection = 0;

        public double TIMER_TIME = 800;
        public double _Timer = -1000;

        public int lever_X;
        public int lever_Y;

        public Tile()
        {
              
        }

        public Tile(Texture2D Texture, Vector2 Position, Color Color, int ID, bool isSolid, TileType Type)
        {
            this.Texture = Texture;
            this.Position = Position;
            this.Color = Color;
            this.ID = ID;
            this.isSolid = isSolid;
            this.Type = Type;
        }

        public Tile(Texture2D Texture, Vector2 Position, Color Color, int ID, bool isSolid, TileType Type, int GemScore, int DoorKeyID, int Power)
        {
            this.Texture = Texture;
            this.Position = Position;
            this.Color = Color;
            this.ID = ID;
            this.isSolid = isSolid;
            this.Type = Type;
            this.GemScore = GemScore;
            this.DoorKeyID = DoorKeyID;
            this.Power = Power;
        }

        public void Update(GameTime gameTime, List<Projectile> Projectiles, ref Texture2D Projectile)
        {
            #region Shooter Logic
            if (Type == TileType.Shooter)
            {
                if (Enabled)
                {
                    if (_Timer == -1000)
                        _Timer = TIMER_TIME;

                    _Timer -= gameTime.ElapsedGameTime.TotalMilliseconds;

                    if (_Timer <= 0)
                    {
                        if (ProjDirection == Direction.Up || ProjDirection == Direction.Down)
                            Projectiles.Add(new Projectile(Projectile, new Vector2((Position.X + (Texture.Width / 2)) - (Projectile.Width / 2), (Position.Y + (Texture.Height / 2))), Color, ProjDirection));
                        else
                            Projectiles.Add(new Projectile(Projectile, new Vector2((Position.X + (Texture.Width / 2)) - (Projectile.Width / 2), (Position.Y + (Texture.Height / 2 / 2))), Color, ProjDirection));

                        _Timer = TIMER_TIME;
                    }
                }
            }
            #endregion

            #region TimerLogic
            if (Enabled && startTimer)
            {
                if (_Timer == -1000)
                    _Timer = TIMER_TIME;

                _Timer -= gameTime.ElapsedGameTime.TotalMilliseconds;

                if (_Timer <= 0)
                {
                    startTimer = false;

                    _Timer = TIMER_TIME;
                }
            }
            #endregion
        }
    }
}
