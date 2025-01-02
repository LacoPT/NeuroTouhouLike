using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;

namespace NeuroTouhouLike
{
    class PlayerBullet
    {
        public Vector2 pos;
        public Vector2 velocity;
    }
    public class GameplayScreen : IGameScreen
    {
        //Constants
        const int PLAYER_HITBOX_SIZE = 10;
        const int PLAYER_BULLET_HITBOX_SIZE = 5;
        const int PLAYER_SPEED = 350;
        const int PLAYER_FIRERATE = 4;
        const int PLAYER_BULLET_VELOCITY = 1200;
        const int INITIAL_POWER_VELOCITY = -250;
        const float FOCUSED_SPEED_COEFF = 0.4f;
        readonly static Color BGColor = new(227, 122, 147, 255);
        readonly static Vector2[] Directions =
        [
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(-1, 0),
            new Vector2(0, -1),
        ];
        //x left, x right, y top, y bottom
        readonly static float[] ScreenBorders =
        [
            350,
            1000,
            50,
            1030
        ];

        //Screen parameters
        readonly static float MOSTLEFT = ScreenBorders[0] + PLAYER_HITBOX_SIZE;
        readonly static float MOSTRIGHT = ScreenBorders[1] - PLAYER_HITBOX_SIZE;
        readonly static float MOSTTOP = ScreenBorders[2] + PLAYER_HITBOX_SIZE;
        readonly static float MOSTBOTTOM = ScreenBorders[3] - PLAYER_HITBOX_SIZE;

        readonly static float SCREEN_WIDTH = ScreenBorders[1] - ScreenBorders[0];
        readonly static float SCREEN_HEIGHT = ScreenBorders[3] - ScreenBorders[2];
        readonly static Vector2 SCREEN_BORDER_MIN = new Vector2(MOSTLEFT, MOSTTOP);
        readonly static Vector2 SCREEN_BORDER_MAX = new Vector2(MOSTRIGHT, MOSTBOTTOM);
        readonly static Vector2 StartPos = new Vector2( MOSTLEFT + SCREEN_WIDTH / 2, MOSTBOTTOM - SCREEN_HEIGHT / 6 );
        readonly static Vector2 Gravity = new Vector2(0, 500);
        readonly static Vector2 MinPowerVelocity = new Vector2(0, float.NegativeInfinity);
        readonly static Vector2 MaxPowerVelocity = new Vector2(float.PositiveInfinity, 400);

        Vector2 PlayerPos = StartPos;
        List<PowerUp> powerUps = [];
        List<PlayerBullet> playerBullets = [];
        List<EnemyBullet> enemyBullets = [];
        List<Enemy> enemies = [];
        int fireFrames = 0;
        bool collision = false;
        float percentPoint = 0.0f;
        float point = 0;

        public void Draw()
        {
            Raylib.ClearBackground(Color.Black);
            DrawEnemyBullets();
            DrawEnemies();
            DrawPlayerBullets();
            DrawPlayer();
            DrawPower();
            DrawUI();
            DrawLevel();
        }

        public void Proccess(float delta)
        {
            PlayerControl(delta);
            PlayerShoot();
            UpdatePlayerBullets(delta);
            PowerUpTest(delta);
            PowerCollisionCheck();
            UpdateEnemies();
            UpdateEnemyBullets(delta);
            DebugButton();
            UpdatePowerUp(delta);
        }

        public void SpawnEnemyBullet(EnemyBullet bullet)
        {
            enemyBullets.Add(bullet);
        }

        public void SpawnEnemy(Enemy enemy)
        {
            enemies.Add(enemy);
            enemy.UpdatePosition(new Vector2(StartPos.X, StartPos.Y / 6 * 2));
        }

        private void UpdateEnemyBullets(float delta)
        {
            foreach(EnemyBullet bullet in enemyBullets)
            {
                bullet.Position += bullet.Velocity * delta;
                enemyBullets = enemyBullets.Where(bullet =>
                                                    bullet.Position.X >= MOSTLEFT - bullet.Raidus * 2
                                                 && bullet.Position.X <= MOSTRIGHT + bullet.Raidus * 2
                                                 && bullet.Position.Y >= MOSTTOP - bullet.Raidus * 2
                                                 && bullet.Position.Y <= MOSTBOTTOM + bullet.Raidus * 2)
                                                 .ToList();
            }
        }

        private void UpdateEnemies()
        {
            foreach(Enemy enemy in enemies)
            {
                enemy.PatternTick();
                enemies = enemies.Where(enemy => enemy.HP > 0).ToList();
            }
        }

        private void UpdatePlayerBullets(float delta)
        {
            foreach(PlayerBullet bullet in playerBullets)
            {
                bullet.pos += bullet.velocity * delta;
                playerBullets = playerBullets.Where(bullet => bullet.pos.Y >= MOSTTOP).ToList();
                foreach(var enemy in enemies)
                {
                    if (Raylib.CheckCollisionCircles(bullet.pos, PLAYER_BULLET_HITBOX_SIZE, enemy.Position, enemy.HitboxSize))
                    {
                        bullet.pos = new Vector2(0, 0);
                        enemy.Hurt(1);
                    }
                }
            }
        }
        private void PlayerShoot()
        {
            if(Raylib.IsKeyDown(KeyboardKey.Z))
            {
                if(fireFrames % PLAYER_FIRERATE == 0)
                {
                    playerBullets.Add(new PlayerBullet
                    {
                        pos = PlayerPos,
                        velocity = new Vector2(0, -PLAYER_BULLET_VELOCITY)
                    }); 
                }
                fireFrames++;
            }
            else
            {
                fireFrames = 0;
            }
        }
        private void PlayerControl(float delta)
        {
            Vector2 Direction = Vector2.Zero;
            if (Raylib.IsKeyDown(KeyboardKey.Right))
            {
                Direction += Directions[0];
            }
            if (Raylib.IsKeyDown(KeyboardKey.Down))
            {
                Direction += Directions[1];
            }
            if (Raylib.IsKeyDown(KeyboardKey.Left))
            {
                Direction += Directions[2];
            }
            if (Raylib.IsKeyDown(KeyboardKey.Up))
            {
                Direction += Directions[3];
            }
            int focused = Raylib.IsKeyDown(KeyboardKey.LeftShift) ? 1 : 0;

            if(Direction != Vector2.Zero)
                Direction = Vector2.Normalize(Direction);
            PlayerPos += delta * Direction * PLAYER_SPEED * (1 - focused * FOCUSED_SPEED_COEFF);

            PlayerPos = Vector2.Clamp(PlayerPos, SCREEN_BORDER_MIN, SCREEN_BORDER_MAX);
        }
        public void PowerUpTest(float delta)
        {
            if (Raylib.IsKeyPressed(KeyboardKey.N))
            {
                powerUps.Add(new PowerUp
                {
                    Position = new Vector2 ( MOSTLEFT + SCREEN_WIDTH / 2, MOSTTOP + SCREEN_HEIGHT / 2 ),
                    Active = true,
                    VelocityPower = new Vector2(0, INITIAL_POWER_VELOCITY)
                });
            }
        }
        private void UpdatePowerUp(float delta)
        {
            foreach (var power in powerUps)
            {
                power.Position += power.VelocityPower * delta;
                power.VelocityPower += Gravity * delta;
                power.VelocityPower = Vector2.Clamp(power.VelocityPower, MinPowerVelocity, MaxPowerVelocity);
                powerUps = powerUps.Where(power => power.Position.Y <= MOSTBOTTOM).ToList();
            }
        }

        public void DebugButton()
        {
            if(Raylib.IsKeyPressed(KeyboardKey.D))
            {
                //Place breakpoint here
                var a = 0;
            }
        }
        private void PowerCollisionCheck(){
            foreach (var power in powerUps)
            {
                collision = Raylib.CheckCollisionCircles(PlayerPos, PLAYER_HITBOX_SIZE, power.Position, PLAYER_HITBOX_SIZE);
                if (collision == true){
                    power.Active = false;
                    percentPoint = (SCREEN_HEIGHT - power.Position.Y) / SCREEN_HEIGHT + 0.25f;
                    point = 1000 * percentPoint;
                    point = (float)Math.Round(point / 10) * 10;
                }
            }
            powerUps = powerUps.Where(p => p.Active).ToList();
        }

        void DrawUI()
        {
            //This shit is legendary shit
            Raylib.DrawRectangle(250, 0, 100, GlobalVariables.WINDOW_HEIGTH, BGColor);
            Raylib.DrawRectangle(250 + 100, 0, (int)SCREEN_WIDTH, 50, BGColor);
            Raylib.DrawRectangle(250 + 100, GlobalVariables.WINDOW_HEIGTH - 50, (int)SCREEN_WIDTH, 50, BGColor);
            Raylib.DrawRectangle(250 + 100 + (int)SCREEN_WIDTH, 0, GlobalVariables.WINDOW_WIDTH - 100 - (int)SCREEN_WIDTH - 500, GlobalVariables.WINDOW_HEIGTH, BGColor);
        }

        void DrawPower()
        {
            foreach (var power in powerUps)
            {
                Raylib.DrawCircleV(power.Position, PLAYER_HITBOX_SIZE, Color.Gold);
            }
        }

        void DrawPlayer()
        {
            Raylib.DrawCircleV(PlayerPos, PLAYER_HITBOX_SIZE, Color.Red);
        }

        void DrawPlayerBullets()
        {
            foreach(var bullet in playerBullets)
            {
                Raylib.DrawCircleV(bullet.pos, PLAYER_BULLET_HITBOX_SIZE, Color.White);
            }
        }

        void DrawLevel()
        {
            string pointText = string.Format("Score: {0}", point);
            Raylib.DrawText(pointText, 675, 80, 20, Color.Green);
        }

        void DrawEnemies()
        {
            foreach(Enemy enemy in enemies)
            {
                Raylib.DrawCircleV(enemy.Position, enemy.HitboxSize, Color.Violet);
            }
        }

        void DrawEnemyBullets()
        {
            foreach(EnemyBullet bullet in enemyBullets)
            {
                Raylib.DrawCircleV(bullet.Position, bullet.Raidus, Color.SkyBlue);
            }    
        }
    }
}
