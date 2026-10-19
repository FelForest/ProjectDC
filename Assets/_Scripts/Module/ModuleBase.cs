using System.Collections.Generic;
using Effects;
using UnityEngine;

namespace Module
{
    [System.Serializable]
    public class ModuleBase : Item
    {
        // 모듈에서 이펙트나 총알의 설정을 해야하는데,
        // 이펙트를 반환 하는게 맞는걸까?
        
        [field : SerializeField] public List<Effect> Effects { get; private set; }
        
        private ModuleData _data;
        
        public ModuleBase(ModuleData data) : base(data)
        {
            _data = data;
            Effects = data.Effects;
        }

        public virtual void Apply(Bullet bullet)
        {
            foreach (var effect in Effects)
            {
                bullet.Effects.Add(effect);
            }
        }
    }
}


