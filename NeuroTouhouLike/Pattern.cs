namespace NeuroTouhouLike
{
    public abstract class Pattern
    {
        protected int FrameCount = 0;
        public virtual void Process(Enemy enemy)
        {
            FrameCount++;
        }
    }
}