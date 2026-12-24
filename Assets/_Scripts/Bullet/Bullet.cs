using System;
using System.Collections.Generic;
using Effects;
using Module;
using UnityEngine;

// 이건 인게임에서 데이터를 담아 내기 위한 컨테이너
// 데이터를 가져와서 객체로 만드는거


public class Bullet : Item
{
    // 특성, 효과, 모듈수, 등급, 티어
    public BulletTier BulletTier { get; private set; }
    public BulletGrade BulletGrade { get; private set; }

    private readonly ModuleBase[] _modules;
    public IReadOnlyList<ModuleBase> Modules { get; }
    
    public List<Effect> Effects { get; private set; }
    
    public BulletStat Stat { get; private set; }
    
    // 테스트용 컬러
    public Color HeadColor { get; private set; }
    public Color BodyColor { get; private set; }

    public event Action OnModuleCHanged;
    
    private readonly BulletData _data;

    public Bullet(BulletData bulletData)
        : this(bulletData, bulletData.Modules)
    {
    }

    public Bullet(BulletData bulletData, ModuleData[] modules)
        : base(bulletData)
    {
        if (modules.Length > bulletData.ModuleSlotCount)
        {
            throw new ArgumentException("모듈 슬롯 수를 초과했습니다.", nameof(modules));
        }

        _data = bulletData;
        BulletTier = bulletData.Tier;
        BulletGrade = bulletData.Grade;
        Effects = new List<Effect>();
        Stat = ScriptableObject.CreateInstance<BulletStat>();

        _modules = new ModuleBase[bulletData.ModuleSlotCount];
        Modules = Array.AsReadOnly(_modules);

        for (int i = 0; i < modules.Length; i++)
        {
            if (modules[i] != null)
            {
                _modules[i] = new ModuleBase(modules[i]);
            }
        }

        Rebuild();

        HeadColor = bulletData.Head;
        BodyColor = bulletData.Body;
    }
    
    // 모듈
        // 수에 맞게 보여주기
        // 변경 하기
        // 모듈 효과 적용하기

    void Rebuild()
    {
        Effects.Clear();
        ResetStat();

        foreach (var module in _modules)
        {
            module?.Apply(this);
        }
    }

    public void SetModule(int slot, Module.ModuleBase module)
    {
        _modules[slot] = module;
        
        Rebuild();
        
        OnModuleCHanged?.Invoke();
    }

    void ResetStat()
    {
        Stat.Damage = _data.Stat.Damage;
        Stat.Penetration = _data.Stat.Penetration;
    }
}
