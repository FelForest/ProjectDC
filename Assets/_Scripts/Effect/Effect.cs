namespace Effects
{
    [System.Serializable]
    public abstract class Effect
    {
        public abstract void Execute(IEffectReceiver target, IEffectReceiver instigator);
        
        public virtual void Execute(IEffectReceiver target, int stack)
        {}
    }
}

