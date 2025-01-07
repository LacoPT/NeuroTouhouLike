namespace NeuroTouhouLike
{
    internal interface IGameScreen
    {
        /// <summary>
        /// Main game loop method used for graphic updates
        /// </summary>
        void Draw();

        /// <summary>
        /// Main game loop method used for controls and collision updates
        /// </summary>
        void Process(float delta);
    }
}
