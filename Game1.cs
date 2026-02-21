using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Net.Mime;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace PhysSim
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D circleTexture;
        private List<Ball> _balls = new List<Ball>();//Code so that balls are rendered by adding it to this list
        Ball bc;
        SpriteFont desc;
        bool Visibility=false;
        bool Paused = false;
        KeyboardState PrevKeyState;
        Gravity GObject;
        


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }
        protected override void Initialize()
        {
            var displayMode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            _graphics.PreferredBackBufferWidth = 1280;   // width in pixels
            _graphics.PreferredBackBufferHeight = 720;   // height in pixels
            _graphics.ApplyChanges();
            base.Initialize();
            Ball bob1 = new Ball(circleTexture, position:new Vector2(1280/30/2,720/30/2), mass: (float)10e13);//Centre when ppm is 30
            Ball bob2 = new Ball(circleTexture, position: new Vector2((1280 / 30 / 2) + 6, (720 / 30 / 2)+12),mass:(float)10e12,velocity:new Vector2(0,(float)-0));
            Ball bob3 = new Ball(circleTexture, position: new Vector2((1280 / 30 / 2) + 3, (720 / 30 / 2)+3));
            _balls.Add(bob1);
            _balls.Add(bob2);
            GObject = new(_balls);

        }


        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            circleTexture = Content.Load<Texture2D>("blueball");
            desc = Content.Load<SpriteFont>("ballwritings");
            
        }


        protected override void Update(GameTime gameTime)
        {


            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                Visibility = true;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.H))
            {
                Visibility = false;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.P) && !PrevKeyState.IsKeyDown(Keys.P))
            {
                Paused = !Paused;
            }


            float groundHeightPixels = _graphics.PreferredBackBufferHeight;
            float wallPixels = _graphics.PreferredBackBufferWidth;



            GObject.ApplyGravity();
            foreach (Ball ball in _balls) //Add any logic for common ball behaviour in this loop
            {   //ball.Forces.Add(new Vector2(0, ball.Mass * 9.81f)); //Gravity force
                ball.KeepInFrame(groundHeightPixels,wallPixels);
                ball.Update(gameTime);
            }
            Ball.DetectCollision(_balls);
            




            base.Update(gameTime);
        }


        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();
            foreach (Ball ball in _balls)  //Draw all balls and show properties
            {
                ball.Draw(_spriteBatch);
                ball.ShowProperties(_spriteBatch, desc,Visibility);
            }
            
            _spriteBatch.End();


            base.Draw(gameTime);
        }
    }
}
