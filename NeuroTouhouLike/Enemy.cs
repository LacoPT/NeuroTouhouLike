using System.Numerics;

namespace NeuroTouhouLike
{
    internal class Enemy
    {
        public int HP { get; private set; } = 200;
        public readonly int HitboxSize = 50;
        public readonly Pattern Pattern = new TestPattern(20);
        public Vector2 Position { get; private set; }

        public void PatternTick()
        {
            Pattern.Process(this);
        }

        public void UpdatePosition(Vector2 newPos)
        {
            Position = newPos;
        }
        public void Hurt(int amount)
        {
            HP -= amount;
        }
    }
}
