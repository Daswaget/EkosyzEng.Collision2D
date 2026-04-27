namespace EkosyzEng.Collision2D;

public struct CellIndex2D(int x, int y)
{
    public int X = x;
    public int Y = y;

    public static bool operator ==(CellIndex2D a, CellIndex2D b)
    {
        return a.X == b.X && a.Y == b.Y;
    }

    public static bool operator !=(CellIndex2D a, CellIndex2D b)
    {
        return a.X != b.X || a.Y != b.Y;
    }

    public override readonly bool Equals(object obj)
    {
        if (obj is not CellIndex2D)
        {
            return false;
        }

        return Equals((CellIndex2D)obj);
    }

    public readonly bool Equals(CellIndex2D other)
    {
        return X == other.X && Y == other.Y;
    }

    public override readonly int GetHashCode()
    {
        return GenerateHashCode((int)X, (int)Y);
    }

    private static int GenerateHashCode(int x, int y)
    {
        return (x << 2) ^ y;
    }
}