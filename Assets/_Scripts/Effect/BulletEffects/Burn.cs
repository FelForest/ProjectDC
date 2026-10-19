using UnityEngine;

namespace Effects
{
    public class Burn : Effect
    {
        public int stack;
        public BuffData Buff;
        
        public override void Execute(IEffectReceiver target, IEffectReceiver instigator)
        {
            // 스택 만큼 버프 생성

            if (Buff != null && stack > 0 && target is Enemy enemy)
            {
                enemy.BuffController.Add(new BuffBase(Buff, stack));
            }
        }
    }
}


