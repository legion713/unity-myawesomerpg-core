using System.Collections.Generic;

public class StatsComponent : IComponent
{
    // owner
    private Actor owner; // 이 컴포넌트가 붙어있는 Actor를 참조할 수 있도록 합니다.
    // 나중에 StatBase와 DerivedStat으로 나눌 거임. 지금은 그냥 편하게 쓰려고 이렇게 해둠.
    
    // 스탯을 저장하는 딕셔너리입니다. 키는 스탯의 이름(예: "Health", "Mana")이고, 값은 BaseStat 객체입니다.
    public Dictionary<string, BaseStat> _stats = new Dictionary<string, BaseStat>();

    public StatsComponent()
    {
        // 기본 생성자에서는 필요한 초기화 작업을 수행할 수 있습니다. 예: 기본 스탯 설정 등.
        Init_PrimaryStats(); // 기본 주 스탯을 초기화합니다.
        Init_OnlyMaxHP(); // MaxHP만 초기화하는 메서드입니다. 나중에 Init_DerivedStats()로 모든 부 스탯을 초기화할 수 있습니다.
    }

    public StatsComponent(int force, int agility, int intelligence, int will, int influence)
    {
        // 생성자에서 필요한 초기화 작업을 수행할 수 있습니다. 예: 기본 스탯 설정 등.
        Init_PrimaryStats(force, agility, intelligence, will, influence); // 주 스탯을 초기화합니다.
        Init_DerivedStats(); // 모든 부 스탯을 초기화합니다.
    }

    // 만약 데이터가 있으면 그걸로 초기화하는 생성자도 만들어도 될 듯. 나중에 JSON이나 ScriptableObject로 스탯 데이터를 관리할 때 유용할 것 같음.
    public BaseStat Set(StatType statType, int baseValue)
    {
        string statName = statType.ToString();
        if (_stats.TryGetValue(statName, out var stat))
        {
            stat.BaseValue = baseValue; // 이미 존재하는 스탯이 있으면 기본값을 업데이트합니다.
            return stat;
        }
        else
        {
            // 없으면 생성
            stat = new BaseStat(statName, baseValue);
            _stats[statName] = stat;
            return stat;
        }
    }

    public BaseStat Get(StatType statType)
    {
        string statName = statType.ToString();

        if (!_stats.TryGetValue(statName, out var stat))
        {
            // 없으면 생성
            stat = new BaseStat(statName);
            _stats[statName] = stat;
        }
        return stat;
    }

    public int GetAbilityModifier(StatType primaryStat)
    {
        // D&D 식 주 스탯 수정치를 반환합니다.
        if (primaryStat == StatType.Force || primaryStat == StatType.Agility || primaryStat == StatType.Intelligence || primaryStat == StatType.Will || primaryStat == StatType.Influence)
        {
            int baseValue = Get(primaryStat).Value; // 해당 주 스탯의 최종 값을 가져옵니다. 모디파이어가 적용된 값입니다.
            return (int)System.Math.Floor((baseValue - 10) / 2.0); // D&D 스타일 수정치 계산 공식입니다.
        }
        else
        {
            return 0; // 주 스탯이 아니면 수정치가 없습니다.
        }
    }

    public int GetDerivedStat(StatType derivedStat)
    {
        // 부 스탯 계산 로직을 여기에 구현할 수 있습니다. 예: MaxHP는 Force에 기반해서 계산하는 식으로.
        switch (derivedStat)
        {
            case StatType.MaxHP:
                return 10 + GetAbilityModifier(StatType.Will) * 2; // 예시: MaxHP는 기본 10 + Will의 수정치 값 * 2
            case StatType.HPRegen:
                return 1 + GetAbilityModifier(StatType.Will) / 5; // 예시: HPRegen은 기본 1 + Will의 수정치 값 / 5
            case StatType.MaxSP:
                return 10 + GetAbilityModifier(StatType.Intelligence) * 2; // 예시: MaxSP는 기본 10 + Intelligence의 수정치 값 * 2
            case StatType.SPRegen:
                return 1 + GetAbilityModifier(StatType.Intelligence) / 5; // 예시: SPRegen은 기본 1 + Intelligence의 수정치 값 / 5
            case StatType.Damage:
                return GetAbilityModifier(StatType.Force); // 예시: Damage는 Force의 수정치 값과 동일
            case StatType.DamageReduction:
                return GetAbilityModifier(StatType.Will) / 5; // 예시: DamageReduction은 Will의 수정치 값 / 5
            case StatType.CriticalChance:
                return GetAbilityModifier(StatType.Agility) / 100; // 예시: CriticalChance는 Agility의 수정치 값 / 100 (퍼센트로 표현)
            case StatType.CriticalDamage:
                return GetAbilityModifier(StatType.Force) / 2; // 예시: CriticalDamage는 Force의 수정치 값 / 2
            case StatType.Initiative:
                return GetAbilityModifier(StatType.Agility); // 예시: Initiative는 Agility의 수정치 값과 동일
            case StatType.MoveRange:
                return 3 + GetAbilityModifier(StatType.Agility) / 5; // 예시: MoveRange는 기본 3 + Agility의 수정치 값 / 5
            case StatType.Evasion:
                return GetAbilityModifier(StatType.Agility) / 100; // 예시: Evasion은 Agility의 수정치 값 / 100 (퍼센트로 표현)
            default:
                return 0; // 정의되지 않은 부 스탯은 0을 반환합니다.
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
    public void Init_PrimaryStats(int force, int agility, int intelligence, int will, int influence)
    {
        Set(StatType.Force, force);
        Set(StatType.Agility, agility);
        Set(StatType.Intelligence, intelligence);
        Set(StatType.Will, will);
        Set(StatType.Influence, influence);
    }

    public void Init_PrimaryStats()
    {
        // 기본값으로 주 스탯을 초기화하는 메서드입니다. 필요에 따라 수정할 수 있습니다.
        Set(StatType.Force, 10);
        Set(StatType.Agility, 10);
        Set(StatType.Intelligence, 10);
        Set(StatType.Will, 10);
        Set(StatType.Influence, 10);
    }
    
    public void Init_DerivedStats()
    {
        // 모든 부 스탯을 계산해서 초기화합니다.
        Set(StatType.MaxHP, GetDerivedStat(StatType.MaxHP));
        Set(StatType.HPRegen, GetDerivedStat(StatType.HPRegen));
        Set(StatType.MaxSP, GetDerivedStat(StatType.MaxSP));
        Set(StatType.SPRegen, GetDerivedStat(StatType.SPRegen));
        Set(StatType.Damage, GetDerivedStat(StatType.Damage));
        Set(StatType.DamageReduction, GetDerivedStat(StatType.DamageReduction));
        Set(StatType.CriticalChance, GetDerivedStat(StatType.CriticalChance));
        Set(StatType.CriticalDamage, GetDerivedStat(StatType.CriticalDamage));
        Set(StatType.Initiative, GetDerivedStat(StatType.Initiative));
        Set(StatType.MoveRange, GetDerivedStat(StatType.MoveRange));
        Set(StatType.Evasion, GetDerivedStat(StatType.Evasion));
    }

    // 이건 테스트용 나중에 지우자
    public void Init_OnlyMaxHP()
    {
        Set(StatType.MaxHP, GetDerivedStat(StatType.MaxHP));
    }
}
