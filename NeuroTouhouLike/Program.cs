using Raylib_cs;

namespace NeuroTouhouLike
{
    internal class Program
    {
        public const string Title = "Neuro game :D";
        public static IGameScreen CurrentScreen = new GameplayScreen();
        public static void Main(string[] args)
        {
            Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
            Raylib.InitWindow((int)GlobalVariables.WindowSize.X, (int)GlobalVariables.WindowSize.Y, Title);
            Raylib.SetTargetFPS(60);
            //TODO:Сделать это нормально, без лишних кастов
            BulletHell.SetGameplayScreen((GameplayScreen)CurrentScreen);
            BulletHell.SpawnEnemy(new Enemy());
            GameplayScreen.Initiate();

            while (!Raylib.WindowShouldClose())
            {
                float delta = Raylib.GetFrameTime();
                CurrentScreen.Process(delta);
                Raylib.BeginDrawing();

                CurrentScreen.Draw();

                Raylib.EndDrawing();
            }
            Raylib.CloseWindow();
        }
    }
}
