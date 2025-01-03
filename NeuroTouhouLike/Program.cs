using Raylib_cs;

namespace NeuroTouhouLike
{
    internal class Program
    {
        const int WINDOW_WIDTH = GlobalVariables.WINDOW_WIDTH;
        const int WINDOW_HEIGHT = GlobalVariables.WINDOW_HEIGTH;
        const string TITLE = "Neuro game :D";
        static IGameScreen currentScreen = new GameplayScreen();
        static void Main(string[] args)
        {
            Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
            Raylib.InitWindow(WINDOW_WIDTH, WINDOW_HEIGHT, TITLE);
            Raylib.SetTargetFPS(60);
            //TODO:Сделать это нормально, без лишних кастов
            BulletHell.SetGameplayScreen((GameplayScreen)currentScreen);
            BulletHell.SpawnEnemy(new Enemy());
            GameplayScreen.PLAYER_TEXTURE = Raylib.LoadTexture("Sprites/Neuro.png");

            while (!Raylib.WindowShouldClose())
            {
                float delta = Raylib.GetFrameTime();
                currentScreen.Proccess(delta);
                Raylib.BeginDrawing();

                currentScreen.Draw();

                Raylib.EndDrawing();
            }
            Raylib.CloseWindow();
        }
    }
}
