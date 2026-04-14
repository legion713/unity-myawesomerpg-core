public class FixedSource : IStatSource
{
    public int BaseValue { get; set; }
    public bool IsDynamic => false;

    public FixedSource(int value) => BaseValue = value;

    public int GetBaseValue() => BaseValue;
}
