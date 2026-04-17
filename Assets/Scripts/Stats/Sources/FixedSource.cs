public class FixedSource : IStatSource
{
    private int _baseValue;
    public bool IsDynamic => false;

    public FixedSource(int value) => _baseValue = value;

    public int GetBaseValue() => _baseValue;
}
