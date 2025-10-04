using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace Poisoned_Rain
{
    public class Game1 : Game
    {
		/// Normal XNA stuff, "graphics" is our interface to the window
        GraphicsDeviceManager graphics;
		
		/// SpriteBatch is how we draw
        SpriteBatch spriteBatch;

		/// Player is simply a sprite that moves left and right
        Player player;
		
		/// Contains all of the rain
        List<Rain> Rain;
		
		/// Text font
        SpriteFont Font;

		/// Some Timer
        double _timer;
        double _timerReset;

		/// Another Timer
        double _rainTimer = 6000;
        double _rainTimerReset = 6000;

		/// More timers
        double _pauseTimer = 200;

		/// Even more tiemrs
        double _powerupTimer;
        bool powerUp = false;
		
		/// General stuff for the game, how much rain's on the screen, the Score, how many points you need to win, and how much Rain is allowed
        int rainCount = 1;
        int Score = 0;
        int rainCap;
        int WinScore;

		/// Speeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeed
        float playerSpeed;
        float addingSpeed = 2f;

		/// Is the game active
        bool Active = true;
		
		/// Is the game paused
        bool Pause = false;
		
		/// Wut, used for pausing? Probably a key lock
        bool Overdraft = false;

        public Game1()
        {
			/// General XNA setup
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
			
			/// Set the screen size
            graphics.PreferredBackBufferWidth = 800;
            graphics.PreferredBackBufferHeight = 600;
        }

		/// Reads in the config file
        private void getConfig()
        {
			/// If the file doesn't exist, make one and give it default settings
            if (!File.Exists("Config.txt"))
            {
                File.WriteAllLines("Config.txt", new String[]
                {
                    "setWinScore(500) - The score that you must reach to win",
                    "setRainCap(24) - How many rain droplets can be on screen at once",
                    "setPlayerSpeed(4) - How fast the player moves",
                    "setRainSpawnTime(2) - How many seconds it takes for the next \"rain wave\" to come, this decreases every time your score is a multiple of 20",
                    "setPowerUpTime(5) - How many seconds the power up lasts"
                });
            }
			
			/// Holds the text from the Config file
            String[] contents = File.ReadAllLines("Config.txt");

			/// Go through each string in the contents array
            foreach (String s in contents)
            {
				/// Splits the data up
				/// Input: "setWinScore(500)"
				/// Pass 1('('): TempString = "500)"
				/// Pass 2(')'): TempString = "500"
				/// Output: value[0] = TempString("500")
                String[] value = s.Split(new char[] { '(', ')' });
				
				/// This just sets the correct values
                if (value[0].Contains("setWinScore"))
                    WinScore = Convert.ToInt32(value[1]);
                if (value[0].Contains("setRainCap"))
                    rainCap = Convert.ToInt32(value[1]);
                if (value[0].Contains("setPlayerSpeed"))
                    playerSpeed = Convert.ToInt32(value[1]);
                if (value[0].Contains("setRainSpawnTime"))
                    _timerReset = Convert.ToInt32(value[1]) * 1000;
                if (value[0].Contains("setPowerUpTime"))
                    _powerupTimer = Convert.ToInt32(value[1]) * 1000;
            }
        }

        protected override void Initialize()
        {
			/// Read in our Config file
            getConfig();

			/// Setup the timer for something
            _timer = _timerReset;

			/// Setup the player, and place him at: X = Middle of screen, Y = Window Height - 70
            player = new Player();
            player.Initialize(Content.Load<Texture2D>("Sprites//Player"), new Vector2(GraphicsDevice.Viewport.Width - (GraphicsDevice.Viewport.Width / 2) - (49 / 2), GraphicsDevice.Viewport.Height - 70));

			/// Setup the List
            Rain = new List<Rain>();

			/// Load in the Font
            Font = Content.Load<SpriteFont>("Font");

			/// XNA
            base.Initialize();
        }

        protected override void LoadContent()
        {
			/// XNA
            spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        protected override void UnloadContent()
        {
			/// XNA
        }

        protected override void Update(GameTime gameTime)
        {
			/// If ESCAPE is pressed, close the game
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                this.Exit();

			/// Check to pause/Unpause
            GetPause(gameTime);
			
			/// Make sure we're not paused, and the game is still running(The player hasn't won yet)
            if (Active && !Pause)
            {
				/// Update the player and the rain
                player.Update(gameTime, GraphicsDevice);
                UpdateRain(gameTime);
				
				/// Check to see if the player wants to, and can use the powerup
                if (Keyboard.GetState().IsKeyDown(Keys.Space) && _powerupTimer > 1)
                    powerUp = true;

				/// If the WinScore isn't infinite, then check to see if the player has won
                if(WinScore != -1)
                    CheckForWin();

				/// Sprint stuff
                if (Keyboard.GetState().IsKeyDown(Keys.LeftShift) || Keyboard.GetState().IsKeyDown(Keys.RightShift))
                    player.Speed = playerSpeed + addingSpeed;
                else
                    player.Speed = playerSpeed;
            }

			/// Check to see if the player wants to reset the game
            CheckForReset();

			/// XNA
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
			/// Clear the screen at tell the spriteBatch we're drawing
            GraphicsDevice.Clear(Color.CornflowerBlue);
            spriteBatch.Begin();

			/// Draw the background, player, and then the rain
            spriteBatch.Draw(Content.Load<Texture2D>("Backgrounds//Background"), new Vector2(0, 0), Color.White);
            player.Draw(spriteBatch);
            DrawRain();

			/// Write whether the player has won or lost
            if (!Active && Score >= WinScore)
                spriteBatch.DrawString(Font, "You win!, Press R to restart", new Vector2(200, 500), Color.White);
            if (!Active && Score < WinScore)
                spriteBatch.DrawString(Font, "You lose! *Sad face*, Press R to restart", new Vector2(100, 500), Color.White);

			/// Write the Powerup timer
            if (powerUp)
                spriteBatch.DrawString(Font, "" + (int) _powerupTimer / 1000, new Vector2(650, 50), Color.White);
				
			/// Write whether the game has paused
            if (Pause)
                spriteBatch.DrawString(Font, "*Paused*", new Vector2(350, 300), Color.White);

			/// Write the player's score
            spriteBatch.DrawString(Font, "Score: " + Score, new Vector2(50, 50), Color.White);
            
			/// Tell the SpriteBatch that we've done drawing, then XNA stuff
            spriteBatch.End();
            base.Draw(gameTime);
        }

        private void UpdateRain(GameTime gameTime)
        {
			/// Update the timers, and setup a random class
            _timer -= gameTime.ElapsedGameTime.TotalMilliseconds;
            _rainTimer -= gameTime.ElapsedGameTime.TotalMilliseconds;
            Random rand = new Random();

			/// Check to see if it's time to add an extra rain drop to the next wave
            if (_rainTimer <= 0)
            {
                _rainTimer = _rainTimerReset;
                rainCount++;
            }

			/// Check to see if the powerup is active and hasn't run out of time
            if (powerUp && _powerupTimer > 0)
            {
                _powerupTimer -= gameTime.ElapsedGameTime.TotalMilliseconds;

                player.Color = Color.Orange;

                if (_powerupTimer <= 0)
                {
                    powerUp = false;
                    player.Color = Color.White;
                }
            }

			/// Check to see if it's time to spawn the next wave of rain
            if (_timer <= 0)
            {
                _timer = _timerReset;

                for (int i = 0; i < rainCount; i++)
                {
                    if (Rain.ToArray().Length >= rainCap)
                        break;
                    
					/// Setup and spawn in the rain, give it a random speed, and set it's X to a random position on screen
                    Rain rain = new Rain();
                    rain.Initialize(Content.Load<Texture2D>("Sprites//Rain"), new Vector2(rand.Next(GraphicsDevice.Viewport.Width), -50), GraphicsDevice);
                    rain.Speed += ((float)Score / 50 - rand.Next(Score / 50) - 0.4f);
					
					/// Speed = (Score / 50) - Random(Score / 50) - 0.4

                    Rain.Add(rain);
                }

				/// If the score is a multiple of 20, then make the rain waves spawn faster
                if (Score % 20 == 0)
                    _timerReset -= 200;
            }

			/// Update the rain, and figure out whether the player has died/A Rain droplet needs to despawn
            for (int i = 0; i < Rain.ToArray().Length; i++)
            {
                Rain current = Rain[i];
                current.Update(gameTime);

                if ((current.Position.Y + current.Texture.Height) >= player.Position.Y && current.Position.X >= player.Position.X && current.Position.X <= player.Position.X + player.Texture.Width && current.Position.Y < 578 && current.Position.Y <= player.Position.Y + 10 && !powerUp)
                {
                    player.Color = Color.Purple;
                    Active = false;
                }

                if (!current.Alive)
                {
                    Rain.RemoveAt(i);
                    Score++;
                }
            }
        }

        private void DrawRain()
        {
			/// Draw the rain
            foreach (Rain r in Rain)
                r.Draw(spriteBatch);
        }

        private void CheckForReset()
        {
			/// Check to see if R is pressed, if it is, reset every value to it's default
            if (Keyboard.GetState().IsKeyDown(Keys.R))
            {
                for (int i = 0; i < Rain.ToArray().Length; i++)
                    Rain.RemoveAt(i);

                _timer = _timerReset;
                _rainTimer = 6000;
                _rainTimerReset = 6000;
                Score = 0;
                rainCount = 1;
                Active = true;
                powerUp = false;

                getConfig();

                player.Initialize(Content.Load<Texture2D>("Sprites//Player"), new Vector2(GraphicsDevice.Viewport.Width - (GraphicsDevice.Viewport.Width / 2) - (49 / 2), GraphicsDevice.Viewport.Height - 70));
            }
        }

		/// Check to see if The Players score is >= to the Score needed to win
        private void CheckForWin()
        {
            if (Score >= WinScore)
                Active = false;
        }

        private void GetPause(GameTime gameTime)
        {
			/// Check to see if P is pressed, and Pause/UNpuase the game
            if (Pause && Keyboard.GetState().IsKeyDown(Keys.P) && !Overdraft)
            {
                Pause = false;
                Overdraft = true;
                _pauseTimer = 200;
            }
            else if (!Pause && Keyboard.GetState().IsKeyDown(Keys.P) && !Overdraft)
            {
                Pause = true;
                Overdraft = true;
                _pauseTimer = 200;
            }

			/// Timer is used to reset the Key Lock
            _pauseTimer -= gameTime.ElapsedGameTime.TotalMilliseconds;

            if (_pauseTimer <= 0)
            {
                Overdraft = false;
                _pauseTimer = 200;
            }
        }
    }
}