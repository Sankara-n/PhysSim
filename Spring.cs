using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace PhysSim
{
    internal class Spring : Force
    {
        Ball ball1;
        Ball ball2;
        float restLength;
        float k; // spring constant
        public Spring(Ball b1, Ball b2, float restLength, float k) : base(Vector2.Zero)
        {
            ball1 = b1;
            ball2 = b2;
            this.restLength = restLength;
            this.k = k;
        }
        public void ApplySpringForce()
        {
            Vector2 delta = ball2.Position - ball1.Position;
            float distance = delta.Length();

            if (distance == 0f)
                return;

            Vector2 direction = delta / distance;

            float extension = distance - restLength;

            // Hooke's law
            Vector2 forceOnBall1 = k * extension * direction;
            Vector2 forceOnBall2 = -forceOnBall1;

            ball1.Forces.Add(forceOnBall1);
            ball2.Forces.Add(forceOnBall2);
        }
    }
}
