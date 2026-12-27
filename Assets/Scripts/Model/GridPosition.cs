using System.Collections;
using System.Collections.Generic;

namespace Hex.Model
{
    public struct GridPosition
    {
        public int Q { get; set; }
        public int R { get; set; }

        public GridPosition(int q, int r)
        {
            Q = q;
            R = r;
        }
        public override string ToString()
        {
            return $"GridPosition ({Q}, {R})";
        }
        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }
        public static bool operator ==(GridPosition a, GridPosition b)
        {
            return a.Equals(b);
        }
        public static bool operator !=(GridPosition a, GridPosition b)
        {
            return !(a == b);
        }
    }
}
