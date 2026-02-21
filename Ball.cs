using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace PhysSim
{   
    internal class Ball
    {
        private static readonly Random rand = new Random();
        public Vector2 Position; // in meters
        public Vector2 Velocity; // in m/s
        public List<Vector2> Forces = new List<Vector2>();// in Newtons
        public Vector2 Acceleration; // in m/s²
        public float Radius; // in meters
        public float Mass;
        public Texture2D Texture { get; set; }

        
        private float pixelsPerMeter = 30f;
       

        public Ball(Texture2D texture, Vector2? position=null,Vector2? velocity=null,Vector2? acceleration=null, float radius = 1f, float mass = 1f)
        {
            Position = position ?? Vector2.Zero;
            Velocity = velocity ?? Vector2.Zero;
            Acceleration = acceleration?? Vector2.Zero;
            Radius = radius;
            Mass = mass;
            Texture = texture;
        }

        public static Ball RandomBall(Texture2D texture, float maxX, float minRadius = 0.25f, float maxRadius = 0.75f)
        {
            float radius = (float)(rand.NextDouble() * (maxRadius - minRadius) + minRadius);
            Vector2 pos = new Vector2((float)rand.NextDouble() * maxX, radius+0.1f);
            Vector2 vel = new Vector2((float)rand.NextDouble() * 20f - 10f, (float)rand.NextDouble() * 20f - 10f);
            return new Ball(texture, pos, vel,Vector2.Zero, radius, radius * radius) { Acceleration = new Vector2(0, 0) };
        }

        
        public void Update(GameTime gameTime)
        {   
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Acceleration = GetTotalForce(Forces) / Mass;
            Velocity += Acceleration * dt;
            Position += Velocity * dt;
            Forces.Clear();
        }


        public void Draw(SpriteBatch spriteBatch)
        {
            Vector2 drawPos = Position * pixelsPerMeter;
            Vector2 origin = new(Texture.Width / 2f, Texture.Height / 2f);
            spriteBatch.Draw(Texture, drawPos, null, Color.White, 0f, origin, 2 * Radius * pixelsPerMeter / Texture.Width, SpriteEffects.None, 0f);

            
        }
        public void ShowProperties(SpriteBatch spriteBatch,SpriteFont desc,bool Visibility) 
        {
            bool Show = Visibility;
            
            if (Show)
            {
                Vector2 drawPos = Position * pixelsPerMeter;
                string write = $"M={Mass}\nVelocity = {Velocity.Length()}";
                Vector2 FontOrigin = desc.MeasureString(write) / 2;
                spriteBatch.DrawString(desc, write, drawPos, Color.Black, 0, FontOrigin, 1.0f, SpriteEffects.None, 0.5f);
            }

        }

        public void KeepInFrame(float groundHeightPixels, float wallPixels) 
        {
            float groundHeightMeters = groundHeightPixels / pixelsPerMeter;
            float wallMeters = wallPixels / pixelsPerMeter;
            float frameInteractionConstant = -0.9f;
            if (Position.Y - Radius <= 0f)
            {
                Position.Y = Radius;
                Velocity.Y = frameInteractionConstant * Velocity.Y;
            }
            if (Position.Y + Radius >= groundHeightMeters)
            {
                Position.Y = groundHeightMeters - Radius;
                Velocity.Y = frameInteractionConstant * Velocity.Y;
            }
            if (Position.X + Radius >= wallMeters)
            {
                Position.X = wallMeters - Radius;
                Velocity.X = frameInteractionConstant * Velocity.X;
            }
            if (Position.X < Radius)
            {
                Position.X = Radius;
                Velocity.X = frameInteractionConstant * Velocity.X;
            }

        }
        public static void HandleCollision(Ball b1,Ball b2) 
        {
            float e = 0.5f;
            Vector2 normalVector = b1.Position - b2.Position;
            Vector2 uNormalVector = Vector2.Normalize(normalVector);
            Vector2 uTangentVector = new Vector2(-uNormalVector.Y, uNormalVector.X);
            var v1n = Vector2.Dot(b1.Velocity, uNormalVector);
            var v2n = Vector2.Dot(b2.Velocity, uNormalVector);
            var v1t = Vector2.Dot(b1.Velocity, uTangentVector);
            var v2t = Vector2.Dot(b2.Velocity, uTangentVector);
            float v1nn = ((b1.Mass - b2.Mass) * v1n + 2 * b2.Mass * v2n) / (b1.Mass + b2.Mass);
            float v2nn = ((b2.Mass - b1.Mass) * v2n + 2 * b1.Mass * v1n) / (b1.Mass + b2.Mass);
            b1.Velocity = (e*v1nn * uNormalVector + v1t * uTangentVector);
            b2.Velocity = (e*v2nn * uNormalVector + v2t * uTangentVector);

            float overlap = b1.Radius + b2.Radius - Vector2.Distance(b1.Position, b2.Position);
            Vector2 correction = uNormalVector * (overlap / 2);

            b1.Position += correction;
            b2.Position -= correction;
        }
        public static void DetectCollision(List<Ball> balls)
        {
            for (int i = 0; i < balls.Count; i++)
            {
                for (int j = i + 1; j < balls.Count; j++)
                {
                    var b1 = balls[i];
                    var b2 = balls[j];
                    if (b1.Radius + b2.Radius >= Vector2.Distance(b1.Position, b2.Position))
                    {
                        HandleCollision(b1, b2);
                    }


                }
            }
        }

        public Vector2 GetTotalForce(List<Vector2>forces) 
        {   
            Vector2 totalForce = Vector2.Zero;
            foreach( Vector2 i in forces)
            {
                totalForce += i;
            }
            return totalForce;
        }

    }
}
