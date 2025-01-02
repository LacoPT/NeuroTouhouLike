using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace NeuroTouhouLike
{
    public class Enemy
    {
        public int HP { get; private set; } = 200;
        public readonly int HitboxSize = 50;
        public readonly Pattern pattern = new SimpleCircularPattern(16);
        public Vector2 Position { get; private set; }
        
        public void PatternTick()
        {
            pattern.Process(this);
        }

        public void UpdatePosition(Vector2 newPos)
        {
            Position = newPos;
        }
        public void Hurt(int Amount)
        {
            HP -= Amount;
        }
    }
}
