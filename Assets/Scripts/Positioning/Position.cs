using System;

public readonly struct Position : IEquatable<Position>
{
    private const float Epsilon = 0.0001f;

    public readonly float X;
    public readonly float Y;

    public Position(float x, float y)
    {
        X = x;
        Y = y;
    }

    public static Position operator +(Position a, Position b)
        => new(a.X + b.X, a.Y + b.Y);

    public static Position operator +(Position a, GridPosition b)
        => new(a.X + b.X, a.Y + b.Y);

    public static bool operator ==(Position a, Position b)
        => a.Equals(b);

    public static bool operator !=(Position a, Position b)
        => !a.Equals(b);

    public override bool Equals(object obj)
        => obj is Position other && Equals(other);

    public bool Equals(Position other)
        => Quantize(X) == Quantize(other.X)
        && Quantize(Y) == Quantize(other.Y);

    public override int GetHashCode()
        => HashCode.Combine(Quantize(X), Quantize(Y));

    private static int Quantize(float value)
        => (int)MathF.Round(value / Epsilon);
}