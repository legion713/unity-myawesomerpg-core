public interface IStatSource
{
    int GetBaseValue();
    bool IsDynamic { get; }
}
