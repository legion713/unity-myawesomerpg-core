using UnityEngine;

public static class PositionExtensions
{
    public static Vector2 ToVector2(this Position position)
        => new(position.X, position.Y);

    public static Vector2Int ToVector2Int(this Position position)
        => new(Mathf.RoundToInt(position.X), Mathf.RoundToInt(position.Y));

    public static Position ToPosition(this Vector2 position)
        => new(position.x, position.y);

    public static Position ToPosition(this Vector2Int position)
        => new(position.x, position.y);
}
