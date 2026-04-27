using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace EkosyzEng.Collision2D;

public class Collider2D : ISpatialHashable2D
{
    public static uint NextUniqueId { get; private set; }
    public static void ResetNextUniqueId() => NextUniqueId = 0;
    private static uint GetNextUniqueId() => NextUniqueId++;
    public uint UniqueId { get; } = GetNextUniqueId();

    public (CellIndex2D, CellIndex2D)? RegisteredHashBounds { get; set; }
    public int QueryId { get; set; }

    public byte LayerMask { get; protected set; }

    public bool IsCollisionInitiator { get; set; }

    public bool IsEnabled { get; private set; }

    public Vector2 Position { get; set; }
    public Vector2 Scale { get; set; }

    public Vector2 Min { get; private set; }
    public Vector2 Max { get; private set; }

    public List<BoundingBox2D> OriginalBoundingBoxes { get; private set; } = [];
    private readonly List<BoundingBox2D> boundingBoxes = [];

    public IEnumerable<BoundingBox2D> BoundingBoxes => boundingBoxes;

    private ICollision2DHandler collisionHandler;
    public ICollision2DHandler CollisionHandler
    {
        get => collisionHandler;
        set => collisionHandler = value ?? DefaultCollision2DHandler.Shared;
    }

    private readonly HashSet<Collider2D> collisionsSet = [];
    private readonly List<Collider2D> collisionsList = [];

    private readonly HashSet<Collider2D> currentStepSet = [];
    private readonly List<Collider2D> currentStepList = [];

    public Collider2D(Vector2 position, Vector2 scale, bool isEnabled = true, bool isCollisionInitiator = true)
    {
        IsCollisionInitiator = isCollisionInitiator;
        IsEnabled = isEnabled;
        Position = position;
        Scale = scale;
        CollisionHandler = null;
        LayerMask = new();
    }

    public Collider2D(Vector2 position, Vector2 scale, byte layerMask, bool isEnabled = true, bool isCollisionInitiator = true) : this(position, scale, isEnabled, isCollisionInitiator)
    {
        LayerMask = layerMask;
    }

    public IReadOnlyList<Collider2D> Collisions => collisionsList;

    public void RecalculateBounds()
    {
        if (OriginalBoundingBoxes.Count == 0)
        {
            Min = Vector2.Zero;
            Max = Vector2.Zero;
            return;
        }

        if (boundingBoxes.Count > OriginalBoundingBoxes.Count)
        {
            boundingBoxes.Clear();
        }
        else if (boundingBoxes.Count < OriginalBoundingBoxes.Count)
        {
            do
            {
                boundingBoxes.Add(new BoundingBox2D());
            }
            while (boundingBoxes.Count < OriginalBoundingBoxes.Count);
        }

        float minX = float.PositiveInfinity;
        float minY = float.PositiveInfinity;
        float maxX = float.NegativeInfinity;
        float maxY = float.NegativeInfinity;

        for (int i = 0; i < OriginalBoundingBoxes.Count; i++)
        {
            BoundingBox2D box = OriginalBoundingBoxes[i];
            box.Transform(Position, Scale, Position);
            box.Normalize();

            boundingBoxes[i] = box;

            minX = Math.Min(minX, box.Min.X);
            minY = Math.Min(minY, box.Min.Y);

            maxX = Math.Max(maxX, box.Max.X);
            maxY = Math.Max(maxY, box.Max.Y);
        }

        Min = new Vector2(minX, minY);
        Max = new Vector2(maxX, maxY);
    }

    public bool CheckCollisions(Collider2D collider)
    {
        if (!IsEnabled || !collider.IsEnabled) return false;

        if (Max.X < collider.Min.X || Min.X > collider.Max.X || Max.Y < collider.Min.Y || Min.Y > collider.Max.Y)
            return false;

        int aCount = boundingBoxes.Count;
        int bCount = collider.boundingBoxes.Count;

        if (aCount == 0 || bCount == 0) return false;
        BoundingBox2D a, b;

        for (int i = 0; i < aCount; i++)
        {
            a = boundingBoxes[i];
            
            if (a.Max.X < collider.Min.X || a.Min.X > collider.Max.X || a.Max.Y < collider.Min.Y || a.Min.Y > collider.Max.Y)
                continue;

            for (int j = 0; j < bCount; j++)
            {
                b = collider.boundingBoxes[j];

                if (a.Intersects(b))
                {
                    if (currentStepSet.Add(collider))
                    {
                        currentStepList.Add(collider);
                    }
                    return true;
                }
            }
        }

        return false;
    }

    public bool CheckCollisionsDoubleSided(Collider2D collider)
    {
        if (!IsEnabled || !collider.IsEnabled) return false;

        if (!IsCollisionInitiator && !collider.IsCollisionInitiator) return false;

        if (Max.X < collider.Min.X || Min.X > collider.Max.X || Max.Y < collider.Min.Y || Min.Y > collider.Max.Y)
            return false;

        int aCount = boundingBoxes.Count;
        int bCount = collider.boundingBoxes.Count;

        if (aCount == 0 || bCount == 0) return false;
        BoundingBox2D a, b;

        for (int i = 0; i < aCount; i++)
        {
            a = boundingBoxes[i];

            if (a.Max.X < collider.Min.X || a.Min.X > collider.Max.X || a.Max.Y < collider.Min.Y || a.Min.Y > collider.Max.Y)
                continue;

            for (int j = 0; j < bCount; j++)
            {
                b = collider.boundingBoxes[j];

                if (a.Intersects(b))
                {
                    if (currentStepSet.Add(collider))
                    {
                        currentStepList.Add(collider);
                        
                        if (collider.currentStepSet.Add(this))
                        {
                            collider.currentStepList.Add(this);
                        }
                    }
                    return true;
                }
            }
        }

        return false;
    }

    public void Activate()
    {
        IsEnabled = true;
    }

    public void Deactivate()
    {
        if (!IsEnabled) return;

        ClearCollisions();
        IsEnabled = false;
    }

    public void ProcessStepCollisions()
    {
        if (currentStepSet.Count == 0 && collisionsSet.Count == 0) return;
        int i;
        Collider2D collider;

        for (i = 0; i < currentStepList.Count; i++)
        {
            collider = currentStepList[i];
            CollisionHandler.OnCollisionStay(collider);
        }

        for (i = 0; i < currentStepList.Count; i++)
        {
            collider = currentStepList[i];
            if (!collisionsSet.Contains(collider))
            {
                CollisionHandler.OnCollisionEnter(collider);
            }
        }

        for (i = 0; i < collisionsList.Count; i++)
        {
            collider = collisionsList[i];
            if (!currentStepSet.Contains(collider))
            {
                CollisionHandler.OnCollisionExit(collider);
            }
        }

        collisionsSet.Clear();
        collisionsList.Clear();

        if (currentStepList.Count > 0)
        {
            collisionsList.AddRange(currentStepList);
            foreach (Collider2D coll in currentStepList)
            {
                collisionsSet.Add(coll);
            }
        }

        currentStepSet.Clear();
        currentStepList.Clear();
    }

    public void ClearCollisions()
    {
        collisionsSet.Clear();
        collisionsList.Clear();
        currentStepSet.Clear();
        currentStepList.Clear();
    }
}
