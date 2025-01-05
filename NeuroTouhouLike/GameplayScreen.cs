using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;

namespace NeuroTouhouLike
{
    public class GameplayScreen : IGameScreen
    {
        //Constants
        //Player parameters
        const int PLAYER_HITBOX_SIZE = 7;
        const int PLAYER_SPEED = 325;
        const int PLAYER_FIRERATE = 4;
        const int PLAYER_BULLET_VELOCITY = 1200;
        const int PLAYER_BULLET_HITBOX_SIZE = 5;
        const float FOCUSED_SPEED_COEFF = 0.4f;

        readonly static Vector2 SourceSize = new Vector2(200, 300);
        readonly static Vector2 TextureSize = new Vector2(75, 100);
        readonly static Rectangle PLAYER_TEXTURE_SOURCE_RECT = new(Vector2.Zero, SourceSize);
        static Rectangle PLAYER_TEXTURE_RECT = new(Vector2.Zero, TextureSize);

        readonly static Vector2[] Directions =
        [
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(-1, 0),
            new Vector2(0, -1),
        ];
        //Game frame and UI parameters
        readonly static Color BGColor = new(227, 122, 147, 255);
        readonly static Rectangle VisibleScreenRect = new(350, 50, 650, 980);
        readonly static Rectangle PlayAreaRect = VisibleScreenRect.Grow(-PLAYER_HITBOX_SIZE);
        readonly static Vector2 START_POS = PlayAreaRect.GetCenter() + new Vector2(0, PlayAreaRect.Height / 3);


        //pickup parameters
        readonly static Vector2 GRAVITY = new Vector2(0, 500);
        readonly static Vector2 MIN_PICKUP_VELOCITY = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
        readonly static Vector2 MAX_PICKUP_VELOCITY = new Vector2(float.PositiveInfinity, 400);
        const int PICKUP_JUMP_STRENGTH = 250;


        //fields that need initialization (usually after the  OpenGL context created)
        public static Texture2D PlayerTexture;
        public static Texture2D GameFrameUITexture;


        //variables
        Vector2 PlayerPos = START_POS;
        //Collections for game enteties
        List<PowerUp> PowerUps = [];
        List<PlayerBullet> PlayerBullets = [];
        List<EnemyBullet> EnemyBullets = [];
        List<Enemy> Enemies = [];

        //Player variables
        int FireFrames = 0;
        float Points = 0;
        bool Focused = false;

        public void Draw()
        {
            Raylib.ClearBackground(Color.Black);
            DrawPlayerBullets();
            DrawPlayer();
            DrawEnemyBullets();
            DrawEnemies();
            DrawPower();
            DrawPlayerHitbox();
            DrawUI();
            DrawScore();
            Raylib.DrawFPS(900, 1000);
        }

        public void Process(float delta)
        {
            PlayerControl(delta);
            PlayerShoot();
            UpdatePlayerBullets(delta);
            PowerUpTest();
            UpdateEnemies();
            UpdateEnemyBullets(delta);
            DebugButton();
            UpdatePowerUp(delta);
        }

        //It's only temporaly static, until Program.cs is refactored
        public static void Initiate()
        {
            //TODO: TextureLoader class or something like that
            string exeDirectory = AppDomain.CurrentDomain.BaseDirectory;
            GameFrameUITexture = Raylib.LoadTexture(exeDirectory + "UI/GameFrame.png");
            PlayerTexture = Raylib.LoadTexture(exeDirectory + "Sprites/Neuro.png");
        }

        public void SpawnEnemyBullet(EnemyBullet bullet)
        {
            EnemyBullets.Add(bullet);
        }

        public void SpawnEnemy(Enemy enemy)
        {
            Enemies.Add(enemy);
            enemy.UpdatePosition(new Vector2(START_POS.X, START_POS.Y / 6 * 2));
        }

        public void SpawnPickup(PowerUp power)
        {
            PowerUps.Add(power);
            power.Velocity = new Vector2(0, -PICKUP_JUMP_STRENGTH);
        }

        private void UpdateEnemyBullets(float delta)
        {
            foreach (EnemyBullet bullet in EnemyBullets)
            {
                bullet.Position += bullet.Velocity * delta;
            }
            EnemyBullets = EnemyBullets.Where(IsBulletWithinScreen).ToList();
        }

        bool IsBulletWithinScreen(EnemyBullet bullet) =>
          PlayAreaRect.Grow(bullet.Raidus).HasPoint(bullet.Position);

        private void UpdateEnemies()
        {
            foreach (Enemy enemy in Enemies)
            {
                enemy.PatternTick();
                enemy.UpdatePosition(enemy.Position + new Vector2(0, 1));
            }
            Enemies = Enemies.Where(enemy => enemy.HP > 0).ToList();
        }

        private void UpdatePlayerBullets(float delta)
        {
            foreach (PlayerBullet bullet in PlayerBullets)
            {
                bullet.Position += bullet.Velocity * delta;
                PlayerBullets = PlayerBullets.Where(bullet => bullet.Position.Y + PLAYER_BULLET_HITBOX_SIZE * 2 >= PlayAreaRect.Position.Y).ToList();
                foreach (var enemy in Enemies)
                {
                    if (Raylib.CheckCollisionCircles(bullet.Position, PLAYER_BULLET_HITBOX_SIZE, enemy.Position, enemy.HitboxSize))
                    {
                        bullet.Position = new Vector2(0, 0);
                        enemy.Hurt(1);
                    }
                }
            }
        }
        private void PlayerShoot()
        {
            if (Raylib.IsKeyDown(KeyboardKey.Z))
            {
                if (FireFrames % PLAYER_FIRERATE == 0)
                {
                    PlayerBullets.Add(new PlayerBullet
                    {
                        Position = PlayerPos + new Vector2(6, 0),
                        Velocity = new Vector2(0, -PLAYER_BULLET_VELOCITY)
                    }); 
                    PlayerBullets.Add(new PlayerBullet
                    {
                        Position = PlayerPos - new Vector2(6, 0),
                        Velocity = new Vector2(0, -PLAYER_BULLET_VELOCITY)
                    });
                }
                FireFrames++;
            }
            else
            {
                FireFrames = 0;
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
            Focused = Raylib.IsKeyDown(KeyboardKey.LeftShift);

            if (Direction != Vector2.Zero)
                Direction = Vector2.Normalize(Direction);
            PlayerPos += delta * Direction * PLAYER_SPEED * (1 - Convert.ToInt32(Focused) * FOCUSED_SPEED_COEFF);

            PlayerPos = PlayAreaRect.ClampPoint(PlayerPos);
        }
        public void PowerUpTest()
        {
            if (Raylib.IsKeyPressed(KeyboardKey.N))
            {
                var power = new PowerUp
                {
                    Position = PlayAreaRect.GetCenter(),
                    Active = true,
                };

                SpawnPickup(power);
            }
        }
        private void UpdatePowerUp(float delta)
        {
            foreach (var power in PowerUps)
            {
                power.Position += power.Velocity * delta;
                power.Velocity += GRAVITY * delta;
                power.Velocity = Vector2.Clamp(power.Velocity, MIN_PICKUP_VELOCITY, MAX_PICKUP_VELOCITY);
                if (power.Position.Y >= PlayAreaRect.BottomRightCorner().Y)
                    power.Active = false;
            }
            PowerCollisionCheck();
            PowerUps = PowerUps.Where(power => power.Active).ToList();
        }

        public void DebugButton()
        {
            if (Raylib.IsKeyPressed(KeyboardKey.D))
            {
                //Place breakpoint here
                var a = 0;
            }
        }
        private void PowerCollisionCheck()
        {
            foreach (var power in PowerUps)
            {
                bool collision = Raylib.CheckCollisionCircles(PlayerPos, PLAYER_HITBOX_SIZE, power.Position, PLAYER_HITBOX_SIZE);
                if (collision)
                {
                    power.Active = false;
                    int gains = 100 * (int)(25 + 50 * (VisibleScreenRect.Height - power.Position.Y) / power.Position.Y);
                    Points += gains;
                }
            }
        }

        void DrawUI()
        {
            //This shit is legendary shit
            /*Raylib.DrawRectangle(250, 0, 100, GlobalVariables.WINDOW_HEIGTH, BGColor);
            Raylib.DrawRectangle(250 + 100, 0, (int)VisibleScreenRect.Width, 50, BGColor);
            Raylib.DrawRectangle(250 + 100, GlobalVariables.WINDOW_HEIGTH - 50, (int)VisibleScreenRect.Width, 50, BGColor);
            Raylib.DrawRectangle(
              250 + 100 + (int)VisibleScreenRect.Width,
              0,
              GlobalVariables.WINDOW_WIDTH - 100 - (int)VisibleScreenRect.Width - 500,
              GlobalVariables.WINDOW_HEIGTH, BGColor
            );*/
            Raylib.DrawTexture(GameFrameUITexture, 250, 0, Color.White);
        }

        void DrawPower()
        {
            foreach (var power in PowerUps)
            {
                Raylib.DrawCircleV(power.Position, PLAYER_HITBOX_SIZE, Color.Gold);
            }
        }

        void DrawPlayer()
        {
            PLAYER_TEXTURE_RECT.Position = PlayerPos;
            Raylib.DrawTexturePro(PlayerTexture, PLAYER_TEXTURE_SOURCE_RECT, PLAYER_TEXTURE_RECT, TextureSize / 2, 0, Color.White);
        }

        private void DrawPlayerHitbox()
        {
            if (Focused)
                Raylib.DrawCircleV(PlayerPos, PLAYER_HITBOX_SIZE, Color.Red);
        }

        void DrawPlayerBullets()
        {
            foreach (var bullet in PlayerBullets)
            {
                Raylib.DrawCircleV(bullet.Position, PLAYER_BULLET_HITBOX_SIZE, Color.White);
            }
        }

        void DrawScore()
        {
            string pointText = string.Format("Score: {0}", Points);
            Raylib.DrawText(pointText, 675, 80, 20, Color.Green);
        }
        void DrawEnemies()
        {
            foreach (Enemy enemy in Enemies)
            {
                Raylib.DrawCircleV(enemy.Position, enemy.HitboxSize, Color.Violet);
            }
        }

        void DrawEnemyBullets()
        {
            foreach (EnemyBullet bullet in EnemyBullets)
            {
                Raylib.DrawCircleV(bullet.Position, bullet.Raidus, Color.SkyBlue);
            }
        }
    }
}
