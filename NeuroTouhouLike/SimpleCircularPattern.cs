using Microsoft.VisualBasic.FileIO;
using System;
using System.Numerics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroTouhouLike
{
    public class SimpleCircularPattern : Pattern
    {
        public const int BULLET_RADIUS = 10;
        public const int BULLET_SPEED = 300;
        public readonly int count = 5;
        readonly int cycleTime = 5;
        readonly int secondaryCycleTime = 1500; 
        float RotationStep = MathF.PI / 12;
        float GlobalRotation = 0;

        public SimpleCircularPattern(int count)
        {
            this.count = count;
        }

        public override void Process(Enemy enemy)
        {
            if(FrameCount % cycleTime == 0)
            {
                float rotationStep = MathF.PI * 2 / count;
                for(int i = 0; i < count; i++)
                {
                    var bullet = new EnemyBullet
                        (
                            position: enemy.Position,
                            velocity: new Vector2(0, BULLET_SPEED).Rotated(i * rotationStep + GlobalRotation),
                            raidus: BULLET_RADIUS
                        ); 
                    BulletHell.SpawnBullet(bullet);
                }
                RotationStep = MathF.Sin(MathF.PI * 2 * FrameCount / secondaryCycleTime);
                GlobalRotation += RotationStep;
                GlobalRotation %= MathF.Tau;
            }
            base.Process(enemy);
            FrameCount = FrameCount % secondaryCycleTime;
        }
    }
}
