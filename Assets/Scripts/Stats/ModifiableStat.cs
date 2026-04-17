using System;
using System.Collections.Generic;

public class ModifiableStat : IStat
{
    public string Name { get; }
    private readonly IStatSource _source;
    private readonly List<StatModifier> _modifiers = new();
    private bool _isDirty = true;
    private int _cachedValue;

    public int BaseValue => _source.GetBaseValue();

    public int Value
    {
        get
        {
            if (_source.IsDynamic)
            {
                SetDirty(); // 동적 소스는 매번 재계산이 필요하므로 더티 플래그를 설정합니다.
            }

            if (_isDirty) RecalculateCache();
            return _cachedValue;
        }
    }

    public ModifiableStat(string name, IStatSource source)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Stat name must not be empty.", nameof(name));
        }

        Name = name;
        _source = source ?? throw new ArgumentNullException(nameof(source));

        if (source is FormulaSource fs)
        {
            fs.Subscribe();
            fs.DependencyChanged += () => SetDirty();
        }
    }

    public ModifiableStat(string name, int baseValue) : this(name, new FixedSource(baseValue))
    {
    }

    public ModifiableStat(string name, int baseValue, Func<int> formula, params ModifiableStat[] dependencies) : this(name, new FormulaSource(baseValue, formula, dependencies))
    {
    }

    public static ModifiableStat Fixed(string name, int baseValue) => new(name, baseValue);
    public static ModifiableStat Formula(string name, int baseValue, Func<int> formula, params ModifiableStat[] dependencies) => new(name, baseValue, formula, dependencies);

    public void AddModifier(StatModifier mod)
    {
        if (Equals(mod, null)) throw new ArgumentNullException(nameof(mod));
        _modifiers.Add(mod);
        SetDirty();
    }

    public void RemoveModifier(StatModifier mod)
    {
        if (_modifiers.Remove(mod))
        {
            SetDirty();
        }
    }

    private void RecalculateCache()
    {
        int flat = 0;
        float percent = 1f;

        foreach (var mod in _modifiers)
        {
            if (mod.Type == ModifierType.Flat)       flat += mod.Value;
            else if (mod.Type == ModifierType.Percent) percent += mod.Value / 100f;
        }

        _cachedValue = (int)((BaseValue + flat) * percent);
        _isDirty = false;
    }

    private void SetDirty()
    {
        _isDirty = true;
        OnStatChanged?.Invoke(Value); // 재계산 후 발행
    }

    public event Action<int> OnStatChanged; // 스탯이 변경될 때 구독자에게 알리는 이벤트
}