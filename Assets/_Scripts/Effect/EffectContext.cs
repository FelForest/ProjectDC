using System.Collections.Generic;
using Effects;

public struct EffectContext
{
    // 타겟
    public IEffectReceiver Target;

    // 효과 주인
    public IEffectReceiver Instigator;
    
    // 효과
    public List<Effect> Effects;
}
