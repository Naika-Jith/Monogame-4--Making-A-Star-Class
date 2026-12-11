
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Monogame_4_Making_A_Star_Class;
using System;
using System.Collections.Generic;


namespace Monogame_4__Making_A_Star_Class
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D shipTexture;
        Rectangle shipRect;

        Texture2D starTexture;

        Rectangle window;

        Random generator;

        Star star1;

        List<Star> stars;

        int shipSpeed = 5;
        int starSpeed = 10;

        //****** OPTION 2 FOR (KEEPING THE STARS COMING)
        //IS COMMENTED OUT ******


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            shipRect = new Rectangle(50, 250, 150, 40);

            generator = new Random();

            base.Initialize();  //is where textures are loaded.
                                //we can't give our Star class a texture
                                //until the textures are loaded.

        }



        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            shipTexture = Content.Load<Texture2D>("Images/enterprise");
            starTexture = Content.Load<Texture2D>("Images/circle");


            star1 = new Star(starTexture, new Rectangle(100, 100, 2, 2), new Vector2(-2, 0), Color.White);

            stars = new List<Star>();


            for (int i = 0; i < 150; i++)
            {
                int x, y;
                x = generator.Next(window.Width);
                y = generator.Next(window.Height);

                int size;
                int speed;
                Color starColor;

                // Create faraway stars (more stars in the background)
                if (i < 110)
                {
                    size = 2;
                    speed = 1;
                    starColor = Color.White * 0.3f; // Makes stars dimmer
                }
                else
                {
                    // Create nearby stars (fewer stars in the foreground)
                    size = 5;
                    speed = 5;
                    starColor = Color.White; // Keeps stars fully bright
                }

                // Create a rectangle using the star's position and size
                Rectangle star = new Rectangle(x, y, size, size);

                // Add the new star to the list with its texture, position, speed, and opacity
                stars.Add(new Star(starTexture, star, new Vector2(-speed, 0), starColor));
            }
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            star1.Update(window);

            foreach (Star star in stars)
            {
                star.SetSpeed(new Vector2(-starSpeed, 0));
                star.Update(window);
            }

            // Move ship up
            if (Keyboard.GetState().IsKeyDown(Keys.Up))
            {
                shipRect.Y -= 5;
            }

            // Move ship down
            if (Keyboard.GetState().IsKeyDown(Keys.Down))
            {
                shipRect.Y += 5;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Right))
            {
                starSpeed = 10; // Speed up
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Left))
            {
                starSpeed = 1; // Slow down
            }

            // Keep ship inside the window
            if (shipRect.Y < 0)
            {
                shipRect.Y = 0;
            }



            if (shipRect.Bottom > window.Height)
            {
                shipRect.Y = window.Height - shipRect.Height;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();

            star1.Draw(_spriteBatch);

            foreach (var star in stars)
                star.Draw(_spriteBatch);

            _spriteBatch.Draw(shipTexture, shipRect, Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
