public interface IStat
{
    int Value { get; } // 스탯의 현재 값을 나타내는 속성

    public void AddModifier(StatModifier modifier); // 스탯에 모디파이어를 추가하는 메서드
    public void RemoveModifier(StatModifier modifier); // 스탯에서 모디파이어를 제거하는 메서드

    // 1. PrimaryStat: 캐릭터의 주요 스탯 (예: 힘, 민첩성, 지능 등)
    // 2. DerivedStat: 주요 스탯을 기반으로 계산되는 스탯 (예: 공격력, 방어력, 체력 등)
    // 3. PoolStat: 캐릭터의 자원 풀을 나타내는 스탯 (예: 체력, 마나, 스태미너 등 재생 가능한 자원)
}
