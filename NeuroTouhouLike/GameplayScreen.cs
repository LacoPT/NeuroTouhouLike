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
        //Player oaremeters

        const int PLAYER_HITBOX_SIZE = 7;
        const int PLAYER_SPEED = 350;
        const int PLAYER_FIRERATE = 4;
        const int PLAYER_BULLET_VELOCITY = 1200;
        const int PLAYER_BULLET_HITBOX_SIZE = 5;
        const float FOCUSED_SPEED_COEFF = 0.4f;

        readonly static Vector2 SourceSize = new Vector2(200, 300);
        readonly static Vector2 TextureSize = new Vector2(75, 112.5f);
        readonly static Rectangle PLAYER_TEXTURE_SOURCE_RECT = new(Vector2.Zero, SourceSize);
        static Rectangle PLAYER_TEXTURE_RECT = new(Vector2.Zero, TextureSize);

        const int PICKUP_JUMP_STRENGTH = 250;
        readonly static Vector2[] Directions =
        [
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(-1, 0),
            new Vector2(0, -1),
        ];
        readonly static Color BGColor = new(227, 122, 147, 255);
        //x left, x right, y top, y bottom
        readonly static Rectangle VisibleScreenRect = new(350, 50, 650, 980);
        readonly static Rectangle PlayAreaRect = VisibleScreenRect.Grow(PLAYER_HITBOX_SIZE);

        //Screen parameters
        //readonly static float MOSTLEFT = PlayAreaRect.X;
        //readonly static float MOSTRIGHT = PlayAreaRect.Y;
        //readonly static float MOSTTOP = PlayAreaRect.X + PlayAreaRect.Width;
        //readonly static float MOSTBOTTOM = PlayAreaRect.Y + PlayAreaRect.Height;

        //The playfield parameters
        //readonly static Vector2 SCREEN_BORDER_MIN = new Vector2(MOSTLEFT, MOSTTOP);
        //readonly static Vector2 SCREEN_BORDER_MAX = new Vector2(MOSTRIGHT, MOSTBOTTOM);


        readonly static Vector2 START_POS = PlayAreaRect.GetCenter();
        readonly static Vector2 GRAVITY = new Vector2(0, 500);
        readonly static Vector2 MIN_PICKUP_VELOCITY = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
        readonly static Vector2 MAX_PICKUP_VELOCITY = new Vector2(float.PositiveInfinity, 400);


        public static Texture2D PLAYER_TEXTURE;

        Vector2 PlayerPos = PlayAreaRect.GetCenter();
        List<PowerUp> powerUps = [];
        List<PlayerBullet> playerBullets = [];
        List<EnemyBullet> enemyBullets = [];
        List<Enemy> enemies = [];
        int fireFrames = 0;
        float points = 0;
        bool focused = false;

        public void Draw()
        {
            Raylib.ClearBackground(Color.Black);
            DrawEnemyBullets();
            DrawEnemies();
            DrawPlayerBullets();
            DrawPlayer();
            DrawPower();
            DrawUI();
            DrawScore();
        }

        public void Proccess(float delta)
        {
            PlayerControl(delta);
            PlayerShoot();
            UpdatePlayerBullets(delta);
            PowerUpTest(delta);
            UpdateEnemies();
            UpdateEnemyBullets(delta);
            DebugButton();
            UpdatePowerUp(delta);
        }
            
        public void Initiate()
        {

        }

        public void SpawnEnemyBullet(EnemyBullet bullet)
        {
            enemyBullets.Add(bullet);
        }

        public void SpawnEnemy(Enemy enemy)
        {
            enemies.Add(enemy);
            enemy.UpdatePosition(new Vector2(START_POS.X, START_POS.Y / 6 * 2));
        }

        public void SpawnPickup(PowerUp power)
        {
            powerUps.Add(power);
            power.Velocity = new Vector2(0, -PICKUP_JUMP_STRENGTH);
        }

        private void UpdateEnemyBullets(float delta)
        {
            foreach(EnemyBullet bullet in enemyBullets)
            {
                bullet.Position += bullet.Velocity * delta;
            }
            enemyBullets = enemyBullets.Where(IsBulletWithinScreen).ToList();
        }
        
        bool IsBulletWithinScreen(EnemyBullet bullet) =>
          PlayAreaRect.Grow(bullet.Raidus).HasPoint(bullet.Position);

        private void UpdateEnemies()
        {
            foreach(Enemy enemy in enemies)
            {
                enemy.PatternTick();
            }
            enemies = enemies.Where(enemy => enemy.HP > 0).ToList();
        }

        private void UpdatePlayerBullets(float delta)
        {
            foreach(PlayerBullet bullet in playerBullets)
            {
                bullet.Position += bullet.Velocity * delta;
                playerBullets = playerBullets.Where(bullet => bullet.Position.Y + PLAYER_BULLET_HITBOX_SIZE * 2 >= PlayAreaRect.Position.Y).ToList();
                foreach(var enemy in enemies)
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
            if(Raylib.IsKeyDown(KeyboardKey.Z))
            {
                if(fireFrames % PLAYER_FIRERATE == 0)
                {
                    playerBullets.Add(new PlayerBullet
                    {
                        Position = PlayerPos,
                        Velocity = new Vector2(0, -PLAYER_BULLET_VELOCITY)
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
            focused = Raylib.IsKeyDown(KeyboardKey.LeftShift);

            if(Direction != Vector2.Zero)
                Direction = Vector2.Normalize(Direction);
            PlayerPos += delta * Direction * PLAYER_SPEED * (1 - Convert.ToInt32(focused) * FOCUSED_SPEED_COEFF);

            PlayerPos = Vector2.Clamp(PlayerPos, PlayAreaRect.TopLeftCorner(), PlayAreaRect.BottomRightCorner());
        }
        public void PowerUpTest(float delta)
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
            foreach (var power in powerUps)
            {
                power.Position += power.Velocity * delta;
                power.Velocity += GRAVITY * delta;
                power.Velocity = Vector2.Clamp(power.Velocity, MIN_PICKUP_VELOCITY, MAX_PICKUP_VELOCITY);
                if (power.Position.Y >= PlayAreaRect.BottomRightCorner().Y)
                    power.Active = false;
            }
            PowerCollisionCheck();
            powerUps = powerUps.Where(power => power.Active).ToList();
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
                bool collision = Raylib.CheckCollisionCircles(PlayerPos, PLAYER_HITBOX_SIZE, power.Position, PLAYER_HITBOX_SIZE);
                if (collision) 
                {
                    power.Active = false;
                    int gains = 100 * (int)(25 + 50 * (VisibleScreenRect.Height - power.Position.Y) / power.Position.Y);
                    points += gains;
                }
            }
        }

        void DrawUI()
        {
            //This shit is legendary shit
            Raylib.DrawRectangle(250, 0, 100, GlobalVariables.WINDOW_HEIGTH, BGColor);
            Raylib.DrawRectangle(250 + 100, 0, (int)VisibleScreenRect.Width, 50, BGColor);
            Raylib.DrawRectangle(250 + 100, GlobalVariables.WINDOW_HEIGTH - 50, (int)VisibleScreenRect.Width, 50, BGColor);
            Raylib.DrawRectangle(
              250 + 100 + (int)VisibleScreenRect.Width,
              0,
              GlobalVariables.WINDOW_WIDTH - 100 - (int)VisibleScreenRect.Width - 500,
              GlobalVariables.WINDOW_HEIGTH, BGColor
            );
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
            PLAYER_TEXTURE_RECT.Position = PlayerPos;
            Raylib.DrawTexturePro(PLAYER_TEXTURE, PLAYER_TEXTURE_SOURCE_RECT, PLAYER_TEXTURE_RECT, TextureSize/2, 0, Color.White);
            //Raylib.DrawTextureRec(PLAYER_TEXTURE, PLAYER_TEXTURE_RECT, PlayerPos, Color.White);
            Raylib.DrawCircleV(PlayerPos, PLAYER_HITBOX_SIZE, Color.Red);
        }

        void DrawPlayerBullets()
        {
            foreach(var bullet in playerBullets)
            {
                Raylib.DrawCircleV(bullet.Position, PLAYER_BULLET_HITBOX_SIZE, Color.White);
            }
        }

        void DrawScore()
        {
            string pointText = string.Format("Score: {0}", points);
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
