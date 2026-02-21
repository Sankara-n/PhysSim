using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using System.Text;
using System.Threading.Tasks;

namespace PhysSim
{
    internal class Force
    {
        public Vector2 ForceVector { get; set; }
        public float Magnitude
        {
            get { return ForceVector.Length(); }
        }
        public Vector2 Direction
        {
            get
            {
                if (Magnitude == 0)
                    return Vector2.Zero;
                return Vector2.Normalize(ForceVector);
            }
        }
        public Force(Vector2 forceVector)
        {
            ForceVector = forceVector;
        }
        

    }
}
