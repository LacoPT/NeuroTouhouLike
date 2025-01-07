namespace NeuroTouhouLike
{
    internal abstract class Pattern
    {
        protected int FrameCount;
        public virtual void Process(Enemy enemy)
        {
            FrameCount++;
        }
    }
}
