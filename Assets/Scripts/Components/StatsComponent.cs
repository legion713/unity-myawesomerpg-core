using System;
using System.Collections.Generic;
using Unity.VisualScripting;

public class StatsComponent : IComponent
{
    // owner
    private Actor owner; // 이 컴포넌트가 붙어있는 Actor를 참조할 수 있도록 합니다.
    // 나중에 StatBase와 DerivedStat으로 나눌 거임. 지금은 그냥 편하게 쓰려고 이렇게 해둠.
    
    // 스탯을 저장하는 딕셔너리입니다. 키는 스탯의 이름(예: "Health", "Mana")이고, 값은 BaseStat 객체입니다.
    public Dictionary<StatType, IStat> _stats = new Dictionary<StatType, IStat>();

    public StatsComponent()
    {
        // 기본 생성자에서는 필요한 초기화 작업을 수행할 수 있습니다. 예: 기본 스탯 설정 등.

    }

    public StatsComponent(int force, int agility, int intelligence, int will, int influence)
    {
        // 생성자에서 필요한 초기화 작업을 수행할 수 있습니다. 예: 기본 스탯 설정 등.
        InitializePrimaryStats(force, agility, intelligence, will, influence);
        InitializeDerivedStats();
    }

    public StatsComponent(ActorDataSO data)
    {
        // ScriptableObject에서 데이터를 받아서 초기화하는 생성자입니다. 나중에 JSON이나 ScriptableObject로 스탯 데이터를 관리할 때 유용할 것 같습니다.
        // 예시: SetFixed(StatType.Force, data.Force); 이런 식으로 데이터를 받아서 스탯을 초기화할 수 있습니다.
        InitializePrimaryStats(data.Force, data.Agility, data.Intelligence, data.Will, data.Influence);
        InitializeDerivedStats();
        // InitializePoolStats();
    }

    // 만약 데이터가 있으면 그걸로 초기화하는 생성자도 만들어도 될 듯. 나중에 JSON이나 ScriptableObject로 스탯 데이터를 관리할 때 유용할 것 같음.
    // public IStat Set(StatType statType, int baseValue)
    // {
    //     if (_stats.TryGetValue(statType, out var stat))
    //     {
    //         stat.BaseValue = baseValue; // 이미 존재하는 스탯이 있으면 기본값을 업데이트합니다.
    //         return stat;
    //     }
    //     else
    //     {
    //         // 없으면 생성
    //         stat = new BaseStat(statType, baseValue);
    //         _stats[statType] = stat;
    //         return stat;
    //     }
    // }

    public void SetFixed(StatType statType, int baseValue)
    {
        // 기본값이 고정된 스탯을 설정하는 메서드입니다. 예: Force, Agility, Intelligence, Will, Influence 같은 주 스탯에 사용합니다.
        // 또한 저항력 같은 고정된 부 스탯에도 사용할 수 있습니다.(PhysicalResistance, FireResistance 등)
        var stat = ModifiableStat.Fixed(statType.ToString(), baseValue);
        _stats[statType] = stat;
    }

    public void SetFormula(StatType statType, int baseValue, Func<int> formula, params ModifiableStat[] dependencies)
    {
        // 공식으로 계산되는 스탯을 설정하는 메서드입니다. 예: Damage, Res 등 부 스탯에 사용합니다.
        var stat = ModifiableStat.Formula(statType.ToString(), baseValue, formula, dependencies);
        _stats[statType] = stat;
    }

    public void SetPool(StatType statType, int baseValue, Func<int> formula, params ModifiableStat[] dependencies)
    {
        // PoolStat을 설정하는 메서드입니다. 예: Health, Mana 같은 재생 가능한 자원 풀에 사용합니다.
        var mod = ModifiableStat.Formula(statType.ToString(), baseValue, formula, dependencies);
        var stat = new PoolStat(statType.ToString(), mod);
        _stats[statType] = stat;
    }

    public IStat GetFixed(StatType statType)
    {
        if (!_stats.TryGetValue(statType, out var stat))
        {
            throw new KeyNotFoundException($"Stat of type {statType} not found.");
        }
        return stat;
    }

    public IStat Get(StatType statType)
    {
        if (!_stats.TryGetValue(statType, out var stat))
        {
            throw new KeyNotFoundException($"Stat of type {statType} not found.");
        }
        return stat;
    }

    private static readonly HashSet<StatType> PrimaryStats = new()
    {
        StatType.Force, StatType.Agility, StatType.Intelligence,
        StatType.Will, StatType.Influence
    };
    public int GetAbilityModifier(StatType primaryStat)
    {
        // D&D 식 주 스탯 수정치를 반환합니다.
        if (!PrimaryStats.Contains(primaryStat)) return 0;

        int baseValue = GetFixed(primaryStat).Value; // 해당 주 스탯의 최종 값을 가져옵니다. 모디파이어가 적용된 값입니다.
        return (int)System.Math.Floor((baseValue - 10) / 2.0); // D&D 스타일 수정치 계산 공식입니다.
    }

    public Func<int> GetDerivedStat(StatType derivedStat)
    {
        // 부 스탯 계산 로직을 여기에 구현할 수 있습니다. 예: MaxHP는 Force에 기반해서 계산하는 식으로.
        switch (derivedStat)
        {
            case StatType.MaxHP:
                return () => 10 + GetAbilityModifier(StatType.Will) * 2; // 예시: MaxHP는 기본 10 + Will의 수정치 값 * 2
            case StatType.HPRegen:
                return () => 1 + GetAbilityModifier(StatType.Will) / 5; // 예시: HPRegen은 기본 1 + Will의 수정치 값 / 5
            case StatType.MaxSP:
                return () => 10 + GetAbilityModifier(StatType.Intelligence) * 2; // 예시: MaxSP는 기본 10 + Intelligence의 수정치 값 * 2
            case StatType.SPRegen:
                return () => 1 + GetAbilityModifier(StatType.Intelligence) / 5; // 예시: SPRegen은 기본 1 + Intelligence의 수정치 값 / 5
            case StatType.DamageBonus:
                return () => GetAbilityModifier(StatType.Will) / 5; // 예시: DamageBonus는 Will의 수정치 값 / 5
            case StatType.CriticalChance:
                return () => GetAbilityModifier(StatType.Agility) / 100; // 예시: CriticalChance는 Agility의 수정치 값 / 100 (퍼센트로 표현)
            case StatType.CriticalDamage:
                return () => GetAbilityModifier(StatType.Force) / 2; // 예시: CriticalDamage는 Force의 수정치 값 / 2
            case StatType.Initiative:
                return () => GetAbilityModifier(StatType.Agility); // 예시: Initiative는 Agility의 수정치 값과 동일
            case StatType.MoveRange:
                return () => 3 + GetAbilityModifier(StatType.Agility) / 5; // 예시: MoveRange는 기본 3 + Agility의 수정치 값 / 5
            case StatType.Evasion:
                return () => GetAbilityModifier(StatType.Agility) / 100; // 예시: Evasion은 Agility의 수정치 값 / 100 (퍼센트로 표현)
            default:
                return () => 0; // 정의되지 않은 부 스탯은 0을 반환합니다.
        }
    }

    public void OnAttach(Actor owner)
    {
        // 컴포넌트가 액터에 부착될 때 호출되는 메서드입니다.
        // 여기서 초기화 작업이 필요하면 하면 됩니다. 예: 스탯 초기화, 이벤트 구독 등.
        this.owner = owner;
    }
    public void OnDetach()
    {
        // 컴포넌트가 액터에서 제거될 때 호출되는 메서드입니다.
        // 여기서 정리 작업이 필요하면 하면 됩니다. 예: 이벤트 구독 해제 등.
        this.owner = null;
    }

    // 스탯 초기화 용 메서드도 만들어보자. 나중에 ActorFactory에서 이걸 호출해서 스탯을 초기화할 수 있도록.
    public void InitializePrimaryStats(int force, int agility, int intelligence, int will, int influence)
    {
        SetFixed(StatType.Force, force);
        SetFixed(StatType.Agility, agility);
        SetFixed(StatType.Intelligence, intelligence);
        SetFixed(StatType.Will, will);
        SetFixed(StatType.Influence, influence);
    }

    public void InitializeDerivedStats()
    {
        var force = GetFixed(StatType.Force) as ModifiableStat;
        var intelligence = GetFixed(StatType.Intelligence) as ModifiableStat;
        var agi = GetFixed(StatType.Agility) as ModifiableStat;
        var will = GetFixed(StatType.Will) as ModifiableStat;
        var influence = GetFixed(StatType.Influence) as ModifiableStat;

        // 모든 부 스탯을 계산해서 초기화합니다.
        SetFormula(StatType.HPRegen, 1, () => GetAbilityModifier(StatType.Force), force);
        SetFormula(StatType.SPRegen, 1, () => GetAbilityModifier(StatType.Intelligence), intelligence);
        SetFormula(StatType.DamageBonus, 0, () => GetAbilityModifier(StatType.Force), force); // 예시: DamageBonus는 Force의 수정치 값 / 5
        SetFixed(StatType.CriticalChance, 0); // CriticalChance는 공식이 아니라 고정값으로 초기화해봅시다. 나중에 필요하면 공식으로 바꿔도 될 듯.
        SetFixed(StatType.CriticalDamage, 1); // CriticalDamage는 공식이 아니라 고정값으로 초기화해봅시다. 나중에 필요하면 공식으로 바꿔도 될 듯.

        SetFormula(StatType.Initiative, 0, () => GetAbilityModifier(StatType.Agility), agi);
        SetFormula(StatType.Evasion, 0, () => GetAbilityModifier(StatType.Agility), agi);

        // 저항력 같은 고정된 부 스탯도 초기화할 수 있습니다. 예시로 PhysicalResistance를 초기화해보겠습니다.
        SetFixed(StatType.PhysicalResistance, 0); // 기본값 0으로
        SetFixed(StatType.FireResistance, 0);
        SetFixed(StatType.WaterResistance, 0);
        SetFixed(StatType.WindResistance, 0);
        SetFixed(StatType.EarthResistance, 0);

        // 이동 속도
        SetFixed(StatType.MoveRange, 10); // MoveRange는 공식이 아니라 고정값으로 초기화해봅시다. 나중에 필요하면 공식으로 바꿔도 될 듯.

        // 체력 및 SP
        SetPool(StatType.MaxHP, 10, () => GetAbilityModifier(StatType.Force) * 2, force);
        SetPool(StatType.MaxSP, 10, () => GetAbilityModifier(StatType.Will) * 2, will);
    }

    // public void InitializePoolStats(StatType poolStatType, ModifiableStat[] dependency)
    // {
    //     // PoolStat을 초기화하는 메서드입니다. 예: Health, Mana 같은 재생 가능한 자원 풀에 사용합니다.
    //     SetPool(poolStatType, 10, () => GetDerivedStat(poolStatType), dependency);
    // }

    // 테스트용으로 하나 만든다.
    public void InitializeMaxHP(ModifiableStat dependencies)
    {
        var _formula = new Func<int>(() => dependencies.Value * 2 + 10); // 예시 공식: Force의 값 * 2 + 10
        SetPool(StatType.MaxHP, 10, _formula, new ModifiableStat[] { dependencies });
    }

    public void InitializeMaxSP(ModifiableStat dependencies)
    {
        var _formula = new Func<int>(() => dependencies.Value * 2 + 10); // 예시 공식: Intelligence의 값 * 2 + 10
        SetPool(StatType.MaxSP, 10, _formula, new ModifiableStat[] { dependencies });
    }

    public void InitializePrimaryStats()
    {
        // 기본값으로 주 스탯을 초기화하는 메서드입니다. 필요에 따라 수정할 수 있습니다.
        SetFixed(StatType.Force, 10);
        SetFixed(StatType.Agility, 10);
        SetFixed(StatType.Intelligence, 10);
        SetFixed(StatType.Will, 10);
        SetFixed(StatType.Influence, 10);
    }
    
    // public void InitializeDerivedStats()
    // {
    //     // 모든 부 스탯을 계산해서 초기화합니다.
    //     Set(StatType.MaxHP, GetDerivedStat(StatType.MaxHP));
    //     Set(StatType.HPRegen, GetDerivedStat(StatType.HPRegen));
    //     Set(StatType.MaxSP, GetDerivedStat(StatType.MaxSP));
    //     Set(StatType.SPRegen, GetDerivedStat(StatType.SPRegen));
    //     Set(StatType.Damage, GetDerivedStat(StatType.Damage));
    //     Set(StatType.DamageReduction, GetDerivedStat(StatType.DamageReduction));
    //     Set(StatType.CriticalChance, GetDerivedStat(StatType.CriticalChance));
    //     Set(StatType.CriticalDamage, GetDerivedStat(StatType.CriticalDamage));
    //     Set(StatType.Initiative, GetDerivedStat(StatType.Initiative));
    //     Set(StatType.MoveRange, GetDerivedStat(StatType.MoveRange));
    //     Set(StatType.Evasion, GetDerivedStat(StatType.Evasion));
    // }

    // 이건 테스트용 나중에 지우자
    // public void Init_OnlyMaxHP()
    // {
    //     Set(StatType.MaxHP, GetDerivedStat(StatType.MaxHP));
    // }
}
