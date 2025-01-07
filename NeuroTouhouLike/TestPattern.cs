using System.Numerics;

namespace NeuroTouhouLike
{
    internal class TestPattern(int count) : Pattern
    {
        public const int BULLET_RADIUS = 10;
        public const int BULLET_SPEED = 300;
        public readonly int Count = count;
        public readonly int CycleTime = 5;
        public readonly int SecondaryCycleTime = 1500;
        public float RotationStep = MathF.PI / 12;
        public float GlobalRotation;

        public override void Process(Enemy enemy)
        {
            if (FrameCount % CycleTime == 0)
            {
                float rotationStep = MathF.PI * 2 / Count;
                for (int i = 0; i < Count; i++)
                {
                    var bullet = new EnemyBullet
                        (
                            position: enemy.Position,
                            velocity: new Vector2(0, BULLET_SPEED).Rotated((i * rotationStep) + GlobalRotation),
                            raidus: BULLET_RADIUS
                        );
                    BulletHell.SpawnBullet(bullet);
                }
                RotationStep = MathF.Sin(MathF.PI * 2 * FrameCount / SecondaryCycleTime);
                GlobalRotation += RotationStep;
                GlobalRotation %= MathF.Tau;
            }
            base.Process(enemy);
            FrameCount %= SecondaryCycleTime;
        }
    }
}
