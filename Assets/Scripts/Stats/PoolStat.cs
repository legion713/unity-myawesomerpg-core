using UnityEngine;

public class PoolStat : IStat   
{
    public string Name { get; private set; } // 스탯의 이름 (예: "Health", "Mana" 등)

    // PoolStat은 재생 가능한 자원 풀을 나타냅니다. 예를 들어, 체력(Health), 마나(Mana), 스태미너(Stamina) 등이 있습니다. 이 클래스는 IStat 인터페이스를 구현하여 Value 속성을 제공합니다.
    private readonly ModifiableStat _maxStat;
    private int _current;

    public int Max => _maxStat.Value; // 버프 포함한 최종 Max
    public int Value => _current;
}
