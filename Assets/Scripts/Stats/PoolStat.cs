using UnityEngine;

public class PoolStat : IStat   
{
    public string Name { get; private set; } // 스탯의 이름 (예: "Health", "Mana" 등)

    // PoolStat은 재생 가능한 자원 풀을 나타냅니다. 예를 들어, 체력(Health), 마나(Mana), 스태미너(Stamina) 등이 있습니다. 이 클래스는 IStat 인터페이스를 구현하여 Value 속성을 제공합니다.
    private readonly ModifiableStat _maxStat;
    private int _current;

    public int Max => _maxStat.Value; // 버프 포함한 최종 Max
    public int Value => _current;

    public PoolStat(string name, ModifiableStat maxStat)
    {
        Name = name;
        _maxStat = maxStat;
        _current = maxStat.Value; // 초기값은 최대값으로 설정
    }

    public event System.Action<int, int> Changed; // (이전값, 현재값)
    public event System.Action Emptied;
    
    public void AddModifier(StatModifier modifier)
    {
        // PoolStat 자체에는 모디파이어를 직접 추가하지 않습니다. 대신 Max Stat에 모디파이어를 추가해야 합니다.
        _maxStat.AddModifier(modifier);
    }

    public void RemoveModifier(StatModifier modifier)
    {
        _maxStat.RemoveModifier(modifier);
    }

    public void Reduce(int amount)
    {
        if (amount <= 0) return;
        int prev = _current;
        _current = System.Math.Max(0, _current - amount);
        Changed?.Invoke(prev, _current);
        if (_current == 0) Emptied?.Invoke();
    }

    public void Restore(int amount)
    {
        if (amount <= 0) return;
        int prev = _current;
        _current = System.Math.Min(Max, _current + amount);
        Changed?.Invoke(prev, _current);
    }
}
