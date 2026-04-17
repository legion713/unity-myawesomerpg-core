using System;
using System.Collections.Generic;

public class FormulaSource : IStatSource
{
    private int _baseValue;
    private readonly Func<int> _formula;
    private readonly ModifiableStat[] _dependencies; // 의존하는 스탯들
    private readonly List<Action<int>> _handlers = new(); // 공식 계산 결과가 변경될 때마다 호출되는 핸들러 리스트입니다.

    public FormulaSource(int value, Func<int> formula, params ModifiableStat[] dependencies)
    {
        _baseValue = value;
        _formula = formula ?? throw new ArgumentNullException(nameof(formula));
        _dependencies = dependencies ?? throw new ArgumentNullException(nameof(dependencies));

    }

    public event Action DependencyChanged;

    public void Subscribe()
    {
        foreach (var dep in _dependencies)
        {
            Action<int> handler = _ => DependencyChanged?.Invoke();
            _handlers.Add(handler);
            dep.OnStatChanged += handler; // 의존하는 스탯의 값이 변경
        }
    }

    public void Unsubscribe()
    {
        foreach (var dep in _dependencies)
        {
            var handler = _handlers.Find(h => h.Target == dep);
            if (handler != null)
            {
                dep.OnStatChanged -= handler; // 의존하는 스탯의 값이 변경될 때 더 이상 알림을 받지 않도록 핸들러를 제거합니다.
                _handlers.Remove(handler);
            }
        }
    }

    public int GetBaseValue() => _formula() + _baseValue; // 공식 계산 결과에 기본값을 더해서 반환합니다.
    public bool IsDynamic => false; // 이제 이벤트로 처리하니까 매번 재계산 불필요
}
