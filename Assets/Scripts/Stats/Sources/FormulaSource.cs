using System;

public class FormulaSource : IStatSource
{
    private readonly Func<int> _formula;
    private readonly ModifiableStat[] _dependencies; // 의존하는 스탯들

    public FormulaSource(Func<int> formula, params ModifiableStat[] dependencies)
    {
        _formula = formula ?? throw new ArgumentNullException(nameof(formula));
        _dependencies = dependencies ?? throw new ArgumentNullException(nameof(dependencies));

    }

    public event Action DependencyChanged;

    public void Subscribe()
    {
        foreach (var dep in _dependencies)
            dep.OnStatChanged += _ => DependencyChanged?.Invoke();
    }

    public void Unsubscribe()
    {
        foreach (var dep in _dependencies)
            dep.OnStatChanged -= _ => DependencyChanged?.Invoke();
    }

    public int GetBaseValue() => _formula();
    public bool IsDynamic => false; // 이제 이벤트로 처리하니까 매번 재계산 불필요
}
