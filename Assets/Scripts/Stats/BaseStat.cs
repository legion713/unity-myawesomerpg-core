using System;
using System.Collections.Generic;

public class BaseStat
{
    // 디버깅 용도 statId
    public string statId; // 스탯의 이름이나 ID를 나타내는 필드입니다. 예를 들어, "Health", "Mana", "Strength" 등으로 사용할 수 있습니다.

    // 기본값과 모디파이어를 관리하는 필드입니다.
    private int _baseValue; // 기본값을 저장하는 필드입니다. 이 값은 스탯의 기본적인 수치를 나타냅니다.
    private readonly List<StatModifier> _modifiers = new List<StatModifier>(); // 스탯에 적용되는 모든 모디파이어를 저장하는 리스트입니다.
    private int _cachedValue; // 계산된 최종 스탯 값을 저장하는 필드입니다. 모디파이어가 변경될 때마다 이 값을 업데이트합니다.
    private bool _isDirty = true; // 모디파이어가 변경될 때마다 이 플래그를 true로 설정하여 캐시된 값을 업데이트해야 함을 나타냅니다.
    
    public int BaseValue
    {
        get => _baseValue; // 기본값을 반환하는 프로퍼티입니다.
        set
        {
            _baseValue = value; // 기본값을 설정하는 프로퍼티입니다. 값이 변경되면 캐시된 값을 업데이트해야 하므로 _isDirty를 true로 설정합니다.
            _isDirty = true;
        }
    }

    public int Value
    {
        get
        {
            if (_isDirty) // 모디파이어가 변경되어 캐시된 값이 더 이상 유효하지 않은 경우
            {
                _cachedValue = CalculateFinalValue(); // 최종 스탯 값을 계산하여 캐시에 저장합니다.
                _isDirty = false; // 캐시가 업데이트되었으므로 _isDirty를 false로 설정합니다.
            }
            return _cachedValue; // 계산된 최종 스탯 값을 반환합니다.
        }
    }

    public BaseStat(string statId, int baseValue = 0)
    {
        // 생성자
        this.statId = statId;
        _baseValue = baseValue;
    }

    public void AddModifier(StatModifier modifier)
    {
        _modifiers.Add(modifier); // 새로운 모디파이어를 리스트에 추가합니다.
        _isDirty = true; // 모디파이어가 변경되었으므로 캐시된 값을 업데이트해야 함을 나타냅니다.
    }

    public void RemoveModifier(StatModifier modifier)
    {
        if (_modifiers.Remove(modifier)) // 모디파이어가 리스트에서 제거되면
        {
            _isDirty = true; // 모디파이어가 변경되었으므로 캐시된 값을 업데이트해야 함을 나타냅니다.
        }
    }

    private int CalculateFinalValue()
    {
        float flat = 0f;
        float percent = 0f;

        foreach (var mod in _modifiers)
        {
            if (mod.Type == ModifierType.Flat)
                flat += mod.Value;
            else if (mod.Type == ModifierType.Percent)
                percent += mod.Value;
        }

        float result = (_baseValue + flat) * (1f + percent); // 기본값에 플랫 모디파이어를 더한 후, 퍼센트 모디파이어를 적용하여 최종 값을 계산합니다.
        int finalValue = (int)MathF.Round(result, MidpointRounding.AwayFromZero);

        return Math.Clamp(finalValue, 0, 999); // 계산된 최종 스탯 값을 반환합니다. (예: 0에서 999 사이로 제한할 수 있습니다.)
    }
}
