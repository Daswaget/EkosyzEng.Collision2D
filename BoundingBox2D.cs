using Microsoft.Xna.Framework;

namespace EkosyzEng.Collision2D;

public struct BoundingBox2D(Vector2 min, Vector2 max)
{
    public Vector2 Min = min;
    public Vector2 Max = max;

    public static BoundingBox2D FromCenter(Vector2 size)
    {
        Vector2 halfSize = size * 0.5f;

        return new BoundingBox2D(-halfSize, halfSize);
    }

    public static BoundingBox2D FromCenter(Vector2 center, Vector2 size)
    {
        Vector2 halfSize = size * 0.5f;

        return new BoundingBox2D(center - halfSize, center + halfSize);
    }

    public readonly bool Intersects(BoundingBox2D value)
    {
        if (value.Min.X < Max.X && Min.X < value.Max.X && value.Min.Y < Max.Y)
        {
            return Min.Y < value.Max.Y;
        }

        return false;
    }

    public static bool Intersects(BoundingBox2D value1, BoundingBox2D value2) => value1.Intersects(value2);

    public void Transform(Vector2 offset, Vector2 scale)
    {
        Min = Min * scale + offset;
        Max = Max * scale + offset;
    }

    public void Transform(Vector2 offset, Vector2 scale, Vector2 origin)
    {
        Min = (Min - origin) * scale + origin + offset;
        Max = (Max - origin) * scale + origin + offset;
    }

    public static BoundingBox2D Transform(BoundingBox2D boundingBox, Vector2 offset, Vector2 scale, Vector2 origin)
    {
        boundingBox.Transform(offset, scale, origin);
        return boundingBox;
    }

    public void Normalize()
    {
        Vector2 tempMax = Vector2.Max(Min, Max);
        Min = Vector2.Min(Min, Max);
        Max = tempMax;
    }

    public static BoundingBox2D Normalize(BoundingBox2D boundingBox)
    {
        boundingBox.Normalize();
        return boundingBox;
    }
}
