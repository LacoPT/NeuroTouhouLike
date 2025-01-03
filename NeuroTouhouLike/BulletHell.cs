using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace NeuroTouhouLike
{
    public static class BulletHell
    {
        static GameplayScreen? gs;

        public static void SpawnBullet(EnemyBullet bullet)
        {
            gs?.SpawnEnemyBullet(bullet);
        }
        public static void SetGameplayScreen(GameplayScreen screen)
        {
            gs = screen;
        }

        public static void SpawnEnemy(Enemy enemy)
        {
            gs?.SpawnEnemy(enemy);
        }
    }
}
