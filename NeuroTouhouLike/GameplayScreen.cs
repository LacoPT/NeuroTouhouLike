using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;

namespace NeuroTouhouLike
{
    internal class GameplayScreen : IGameScreen
    {
        //comment
        const int PLAYER_HITBOX_SIZE = 10;
        const int PLAYER_SPEED = 350;
        const float FOCUSED_SPEED_COEFF = 0.4f;
        readonly static Vector2 StartPos = new(675, 900);
        readonly static Color BGColor = new(227, 122, 147, 255);
        readonly static Vector2[] Directions =
        [
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(-1, 0),
            new Vector2(0, -1),
        ];

        Vector2 PlayerPos = StartPos;
        
        public void Draw()
        {
            Raylib.ClearBackground(Color.Black);
            DrawUI();
            DrawPlayer();
        }

        public void Proccess(float delta)
        {
            Vector2 Direction = Vector2.Zero;
            if(Raylib.IsKeyDown(KeyboardKey.Right))
            {
                Direction += Directions[0];
            }
            if(Raylib.IsKeyDown(KeyboardKey.Down))
            {
                Direction += Directions[1];
            }
            if(Raylib.IsKeyDown(KeyboardKey.Left))
            {
                Direction += Directions[2];
            }
            if(Raylib.IsKeyDown(KeyboardKey.Up))
            {
                Direction += Directions[3];
            }
            int focused = Raylib.IsKeyDown(KeyboardKey.LeftShift) ? 1 : 0;
            PlayerPos += delta * Direction * PLAYER_SPEED * (1 - focused * FOCUSED_SPEED_COEFF);
       }

        void DrawUI()
        {
            Raylib.DrawRectangle(250, 0, GlobalVariables.WINDOW_WIDTH-500, GlobalVariables.WINDOW_HEIGTH, BGColor);
            Raylib.DrawRectangle(350, 50, 650, 980, Color.Black);
        }

        void DrawPlayer()
        {
            Raylib.DrawCircleV(PlayerPos, PLAYER_HITBOX_SIZE, Color.Red);
        }
    }
}
