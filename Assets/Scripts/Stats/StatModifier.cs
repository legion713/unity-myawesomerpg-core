public readonly struct StatModifier
{
    public readonly int Value;
    public readonly ModifierType Type;
    public readonly object Source; // 모디파이어의 출처를 나타내는 필드입니다. 예를 들어, 아이템, 버프, 스킬 등에서 온 모디파이어를 구분할 수 있습니다.

    public StatModifier(int value, ModifierType type, object source)
    {
        Value = value;
        Type = type;
        Source = source;
    }
}

