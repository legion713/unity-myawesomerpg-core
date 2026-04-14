using System;

// 논리 좌표(격자) 전용 타입
public readonly struct GridPosition : IEquatable<GridPosition>
{
    public readonly int X;
    public readonly int Y;

    public GridPosition(int x, int y)
    {
        X = x;
        Y = y;
    }

    public static GridPosition operator +(GridPosition a, GridPosition b)
        => new(a.X + b.X, a.Y + b.Y);

    public static bool operator ==(GridPosition a, GridPosition b)
        => a.X == b.X && a.Y == b.Y;

    public static bool operator !=(GridPosition a, GridPosition b)
        => !(a == b);

    public override bool Equals(object obj)
    {
        return obj is GridPosition other && Equals(other);
    }

    public bool Equals(GridPosition other)
    {
        return X == other.X && Y == other.Y;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }
}
