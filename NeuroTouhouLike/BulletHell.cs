namespace NeuroTouhouLike
{
    internal static class BulletHell
    {
        public static GameplayScreen? GS;

        public static void SpawnBullet(EnemyBullet bullet) => GS?.SpawnEnemyBullet(bullet);
        public static void SetGameplayScreen(GameplayScreen screen) => GS = screen;

        public static void SpawnEnemy(Enemy enemy) => GS?.SpawnEnemy(enemy);
    }
}
