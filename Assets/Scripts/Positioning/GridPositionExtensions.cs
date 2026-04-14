using UnityEngine;

public static class GridPositionExtensions
{
    public static Vector2Int ToVector2Int(this GridPosition position)
        => new(position.X, position.Y);

    public static GridPosition ToGridPosition(this Vector2Int position)
        => new(position.x, position.y);
}
