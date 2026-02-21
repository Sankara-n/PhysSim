using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace PhysSim
{
    internal class Gravity : Force
    {
        List<Ball> balls = new List<Ball>();
        Vector2 direction; // unit vector from b2 to b1
        float distance;
        float G = 6.67430e-11f; // Gravitational constant
        public Gravity(List<Ball> balls): base(Vector2.Zero)
        {
            this.balls = balls;

        }
        public void CalculateGravity(Ball b1,Ball b2)
        {
            direction = Vector2.Normalize( b2.Position - b1.Position);
            distance = Vector2.Distance(b1.Position, b2.Position);
            Vector2 force = -G * b1.Mass * b2.Mass * direction / (distance * distance);
            b1.Forces.Add(-force);
            b2.Forces.Add(force);

                
        }
        public void ApplyGravity()
        {
            for (int i = 0; i < balls.Count; i++)
            {
                for (int j = i + 1; j < balls.Count; j++)
                {
                    var b1 = balls[i];
                    var b2 = balls[j];
                    if (b1.Position!=b2.Position)
                    {
                        CalculateGravity(b1, b2);
                    }


                }
            }
        }
    }
}
