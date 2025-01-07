namespace NeuroTouhouLike
{
    internal interface IGameScreen
    {
        /// <summary>
        /// Main game loop method used for graphic updates
        /// </summary>
        public void Draw();
        /// <summary>
        /// Main game loop method used for controls and collision updates 
        /// </summary>
        public void Process(float delta);
    }
}
