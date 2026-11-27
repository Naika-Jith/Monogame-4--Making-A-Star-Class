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

             Random generator = new Random();

            star1 = new Star(starTexture, new Rectangle(100, 100, -2, 2), new Vector2(-2, 0));


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            shipTexture = Content.Load<Texture2D>("Images/enterprise");
            starTexture = Content.Load<Texture2D>("Images/circle");
           
            

        }
                           
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            star1.Update();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            star1.Draw(_spriteBatch);
            _spriteBatch.Draw(shipTexture, shipRect, Color.White); 

            _spriteBatch.End();




            base.Draw(gameTime);
        }
    }
}
