using System;
using System.Collections.Generic;

namespace EkosyzEng.Collision2D.ECS;

public class CollisionLayer2D
{
    private readonly List<Collider2D> colliders;
    public IReadOnlyCollection<Collider2D> Colliders => colliders;
    private readonly Dictionary<Collider2D, int> registeredColliders;
    public int Count => colliders.Count;

    public LayerMatrix LayerMaskMatrix { get; }

    public CollisionLayer2D(LayerMatrix layerMaskMatrix)
    {
        colliders = [];
        registeredColliders = new(ReferenceEqualityComparer.Instance);
        LayerMaskMatrix = layerMaskMatrix ?? throw new ArgumentNullException(nameof(layerMaskMatrix));
    }

    public CollisionLayer2D(LayerMatrix layerMaskMatrix, int capacity)
    {
        colliders = new(capacity);
        registeredColliders = new(capacity, ReferenceEqualityComparer.Instance);
        LayerMaskMatrix = layerMaskMatrix ?? throw new ArgumentNullException(nameof(layerMaskMatrix));
    }

    public bool Register(Collider2D collider)
    {
        ArgumentNullException.ThrowIfNull(collider);

        if (registeredColliders.TryAdd(collider, colliders.Count))
        {
            colliders.Add(collider);
            return true;
        }

        return false;
    }

    public bool Remove(Collider2D collider)
    {
        if (registeredColliders.TryGetValue(collider, out int index))
        {
            int lastIndex = colliders.Count - 1;

            if (index != lastIndex)
            {
                Collider2D last = colliders[lastIndex];
                colliders[index] = last;
                registeredColliders[last] = index;
            }

            colliders.RemoveAt(lastIndex);
            registeredColliders.Remove(collider);
            return true;
        }

        return false;
    }

    public void Clear()
    {
        colliders.Clear();
        registeredColliders.Clear();
    }
}
