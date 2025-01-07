using System.Numerics;

namespace NeuroTouhouLike
{
    internal class EnemyBullet
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public int Raidus;

        public EnemyBullet(Vector2 position, Vector2 velocity, int raidus)
        {
            Position = position;
            Velocity = velocity;
            Raidus = raidus;
        }
    }
}
