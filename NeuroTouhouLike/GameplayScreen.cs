using System.Data;
using System.Numerics;
using Raylib_cs;

namespace NeuroTouhouLike
{
    internal class GameplayScreen : IGameScreen
    {
        //Constants
        //Player parameters
        public const int PlayerHitboxSize = 7;
        public const int PlayerSpeed = 325;
        public const int PlayerFirerate = 4;
        public const int PlayerBulletVelocity = 1200;
        public const int PlayerBulletHitboxSize = 5;
        public const float FocusedSpeedCoefficient = 0.4f;

<<<<<<< HEAD
        public static readonly Vector2 SourceSize = new(200, 300);
        public static readonly Vector2 TextureSize = new(75, 112.5f);
        public static readonly Rectangle PlayerTextureSourceRect = new(Vector2.Zero, SourceSize);
        public static Rectangle PlayerTextureRect = new(Vector2.Zero, TextureSize);
=======
        readonly static Vector2 SourceSize = new Vector2(200, 300);
        readonly static Vector2 TextureSize = new Vector2(75, 100);
        readonly static Rectangle PLAYER_TEXTURE_SOURCE_RECT = new(Vector2.Zero, SourceSize);
        static Rectangle PLAYER_TEXTURE_RECT = new(Vector2.Zero, TextureSize);
>>>>>>> 778082ab6877879a35afbc04339adbcac291225c

        public static readonly Vector2[] Directions =
        [
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(-1, 0),
            new Vector2(0, -1),
        ];
        //Game frame and UI parameters
        public static readonly Color BGColor = new(227, 122, 147, 255);
        public static readonly Rectangle VisibleScreenRect = new(350, 50, 650, 980);
        public static readonly Rectangle PlayAreaRect = VisibleScreenRect.Grow(-PlayerHitboxSize);
        public static readonly Vector2 StartPos = PlayAreaRect.GetCenter() + new Vector2(0, PlayAreaRect.Height / 3);


        //pickup parameters
        public static readonly Vector2 Gravity = new(0, 500);
        public static readonly Vector2 MinPickupVelocity = new(float.NegativeInfinity, float.NegativeInfinity);
        public static readonly Vector2 MaxPickupVelocity = new(float.PositiveInfinity, 400);
        public const int PickupJumpStrength = 250;


        //fields that need initialization (usually after the  OpenGL context created)
        private static Texture2D PlayerTexture;
        private static Texture2D GameFrameUITexture;

        //variables
        public Vector2 PlayerPos = StartPos;
        //Collections for game enteties
        public List<PowerUp> PowerUps = [];
        public List<PlayerBullet> PlayerBullets = [];
        public List<EnemyBullet> EnemyBullets = [];
        public List<Enemy> Enemies = [];

        //Player variables
        public int FireFrames;
        public float Points;
        public bool Focused;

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

        //It's only temporaly public static, until Program.cs is refactored
        public static void Initiate()
        {
            //TODO: TextureLoader class or something like that
            string exeDirectory = AppDomain.CurrentDomain.BaseDirectory;
            GameFrameUITexture = Raylib.LoadTexture(exeDirectory + "UI/GameFrame.png");
            PlayerTexture = Raylib.LoadTexture(exeDirectory + "Sprites/Neuro.png");
        }

        public void SpawnEnemyBullet(EnemyBullet bullet) => EnemyBullets.Add(bullet);

        public void SpawnEnemy(Enemy enemy)
        {
            Enemies.Add(enemy);
            enemy.UpdatePosition(new Vector2(StartPos.X, StartPos.Y / 6 * 2));
        }

        public void SpawnPickup(PowerUp power)
        {
            PowerUps.Add(power);
            power.Velocity = new Vector2(0, -PickupJumpStrength);
        }

        private void UpdateEnemyBullets(float delta)
        {
            foreach (EnemyBullet bullet in EnemyBullets)
            {
                bullet.Position += bullet.Velocity * delta;
            }
            EnemyBullets = [.. EnemyBullets.Where(IsBulletOnScreen)];
        }

        public static bool IsBulletOnScreen(EnemyBullet bullet) =>
          PlayAreaRect.Grow(bullet.Raidus).HasPoint(bullet.Position);

        private void UpdateEnemies()
        {
            foreach (Enemy enemy in Enemies)
            {
                enemy.PatternTick();
                enemy.UpdatePosition(enemy.Position + new Vector2(0, 1));
            }
            Enemies = [.. Enemies.Where(static enemy => enemy.HP > 0)];
        }

        private void UpdatePlayerBullets(float delta)
        {
            foreach (PlayerBullet bullet in PlayerBullets)
            {
                bullet.Position += bullet.Velocity * delta;
                PlayerBullets = PlayerBullets
                    .Where(static bullet => bullet.Position.Y + (PlayerBulletHitboxSize * 2) >= PlayAreaRect.Position.Y)
                    .ToList();
                foreach (Enemy enemy in Enemies)
                {
                    if (Raylib.CheckCollisionCircles(bullet.Position, PlayerBulletHitboxSize, enemy.Position, enemy.HitboxSize))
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
                if (FireFrames % PlayerFirerate == 0)
                {
                    PlayerBullets.Add(new PlayerBullet
                    {
<<<<<<< HEAD
                        Position = PlayerPos,
                        Velocity = new Vector2(0, -PlayerBulletVelocity)
=======
                        Position = PlayerPos + new Vector2(6, 0),
                        Velocity = new Vector2(0, -PLAYER_BULLET_VELOCITY)
                    }); 
                    PlayerBullets.Add(new PlayerBullet
                    {
                        Position = PlayerPos - new Vector2(6, 0),
                        Velocity = new Vector2(0, -PLAYER_BULLET_VELOCITY)
>>>>>>> 778082ab6877879a35afbc04339adbcac291225c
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
            Vector2 direction = Vector2.Zero;
            if (Raylib.IsKeyDown(KeyboardKey.Right))
            {
                direction += Directions[0];
            }
            if (Raylib.IsKeyDown(KeyboardKey.Down))
            {
                direction += Directions[1];
            }
            if (Raylib.IsKeyDown(KeyboardKey.Left))
            {
                direction += Directions[2];
            }
            if (Raylib.IsKeyDown(KeyboardKey.Up))
            {
                direction += Directions[3];
            }
            Focused = Raylib.IsKeyDown(KeyboardKey.LeftShift);

            if (direction != Vector2.Zero)
            {
                direction = Vector2.Normalize(direction);
            }

            PlayerPos += delta * direction * PlayerSpeed * (1 - (Convert.ToInt32(Focused) * FocusedSpeedCoefficient));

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
            foreach (PowerUp power in PowerUps)
            {
                power.Position += power.Velocity * delta;
                power.Velocity += Gravity * delta;
                power.Velocity = Vector2.Clamp(power.Velocity, MinPickupVelocity, MaxPickupVelocity);
                if (power.Position.Y >= PlayAreaRect.BottomRightCorner().Y)
                {
                    power.Active = false;
                }
            }
            PowerCollisionCheck();
            PowerUps = PowerUps.Where(static power => power.Active).ToList();
        }

        public void DebugButton()
        {
            if (Raylib.IsKeyPressed(KeyboardKey.D))
            {
                //Place breakpoint here
                int a = 0;
            }
        }
        private void PowerCollisionCheck()
        {
            foreach (PowerUp power in PowerUps)
            {
                bool collision = Raylib.CheckCollisionCircles(PlayerPos, PlayerHitboxSize, power.Position, PlayerHitboxSize);
                if (collision)
                {
                    power.Active = false;
                    int gains = 100 * (int)(25 + (50 * (VisibleScreenRect.Height - power.Position.Y) / power.Position.Y));
                    Points += gains;
                }
            }
        }

        public void DrawUI()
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

        public void DrawPower()
        {
            foreach (PowerUp power in PowerUps)
            {
                Raylib.DrawCircleV(power.Position, PlayerHitboxSize, Color.Gold);
            }
        }

        public void DrawPlayer()
        {
            PlayerTextureRect.Position = PlayerPos;
            Raylib.DrawTexturePro(PlayerTexture, PlayerTextureSourceRect, PlayerTextureRect, TextureSize / 2, 0, Color.White);
        }

        private void DrawPlayerHitbox()
        {
            if (Focused)
            {
                Raylib.DrawCircleV(PlayerPos, PlayerHitboxSize, Color.Red);
            }
        }

        public void DrawPlayerBullets()
        {
            foreach (PlayerBullet bullet in PlayerBullets)
            {
                Raylib.DrawCircleV(bullet.Position, PlayerBulletHitboxSize, Color.White);
            }
        }

        public void DrawScore()
        {
            string pointText = $"Score: {Points}";
            Raylib.DrawText(pointText, 675, 80, 20, Color.Green);
        }
        public void DrawEnemies()
        {
            foreach (Enemy enemy in Enemies)
            {
                Raylib.DrawCircleV(enemy.Position, enemy.HitboxSize, Color.Violet);
            }
        }

        public void DrawEnemyBullets()
        {
            foreach (EnemyBullet bullet in EnemyBullets)
            {
                Raylib.DrawCircleV(bullet.Position, bullet.Raidus, Color.SkyBlue);
            }
        }
    }
}
