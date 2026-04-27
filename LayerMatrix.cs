using System;
using System.Collections;

namespace EkosyzEng.Collision2D;

public class LayerMatrix
{
    public const int MaxLayerCount = 46340;

    private readonly BitArray matrix;
    private readonly int layerCount;
    public int LayerCount => layerCount;

    public LayerMatrix(int layerCount, bool defaultValue)
    {
        if (layerCount <= 0 || layerCount > MaxLayerCount)
        {
            throw new ArgumentOutOfRangeException(nameof(layerCount));
        }

        this.layerCount = layerCount;
        matrix = new BitArray(layerCount * layerCount, defaultValue);
    }

    public LayerMatrix(int layerCount) : this(layerCount, false) { }

    public void Set(int layerA, int layerB, bool value)
    {
        matrix[layerA * layerCount + layerB] = value;
    }

    public void SetSymmetric(int layerA, int layerB, bool value)
    {
        matrix[layerA * layerCount + layerB] = value;
        matrix[layerB * layerCount + layerA] = value;
    }

    public bool CanCollide(int layerA, int layerB)
    {
        return matrix[layerA * layerCount + layerB];
    }

    public bool IsValidLayer(int layer) => layer >= 0 && layer < layerCount;
}
