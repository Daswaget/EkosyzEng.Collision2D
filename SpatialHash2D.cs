using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace EkosyzEng.Collision2D;

public class SpatialHash2D<T> where T : ISpatialHashable2D
{
    public readonly List<T>[] Grid;

    private readonly List<T> queryBucket;
    private int queryId;

    public int Width;
    public int Height;

    public readonly Vector2 Position;

    public readonly int CellSize;

    public SpatialHash2D(int width, int height, int cellSize, Vector2 position)
    {
        Grid = new List<T>[width * height];
        queryBucket = [];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Grid[y * width + x] = [];
            }
        }

        Width = width;
        Height = height;

        CellSize = cellSize;
        Position = position;
    }

    public CellIndex2D GetCellIndex(Vector2 position)
    {
        float inverseCellSize = 1f / CellSize;

        float localX = (position.X - Position.X) * inverseCellSize;
        float localY = (position.Y - Position.Y) * inverseCellSize;

        int x = (int)Math.Floor(localX);
        int y = (int)Math.Floor(localY);

        int clampedX = Math.Min(Width - 1, Math.Max(0, x));
        int clampedY = Math.Min(Height - 1, Math.Max(0, y));

        return new CellIndex2D(clampedX, clampedY);
    }

    public void Insert(T collider, Vector2 topLeftBounds, Vector2 bottomRightBounds)
    {
        CellIndex2D startCoordinates = GetCellIndex(topLeftBounds);
        CellIndex2D endCoordinates = GetCellIndex(bottomRightBounds);

        collider.RegisteredHashBounds = (startCoordinates, endCoordinates);

        for (int x0 = startCoordinates.X, x1 = endCoordinates.X; x0 <= x1; x0++)
        {
            for (int y0 = startCoordinates.Y, y1 = endCoordinates.Y; y0 <= y1; y0++)
            {
                Grid[y0 * Width + x0].Add(collider);
            }
        }
    }

    public void Remove(T collider)
    {
        if (collider.RegisteredHashBounds != null)
        {
            (CellIndex2D, CellIndex2D) colliderHashBounds = ((CellIndex2D, CellIndex2D))collider.RegisteredHashBounds;

            CellIndex2D startCoordinates = colliderHashBounds.Item1;
            CellIndex2D endCoordinates = colliderHashBounds.Item2;

            collider.RegisteredHashBounds = null;

            for (int x0 = startCoordinates.X, x1 = endCoordinates.X; x0 <= x1; x0++)
            {
                for (int y0 = startCoordinates.Y, y1 = endCoordinates.Y; y0 <= y1; y0++)
                {
                    Grid[y0 * Width + x0].Remove(collider);
                }
            }
        }
    }

    public void UpdateCollider(T collider, Vector2 topLeftBounds, Vector2 bottomRightBounds)
    {
        if (ColliderHasMovedCells(collider, topLeftBounds, bottomRightBounds))
        {
            Remove(collider);
            Insert(collider, topLeftBounds, bottomRightBounds);
        }
    }

    public bool ColliderHasMovedCells(T collider, Vector2 topLeftBounds, Vector2 bottomRightBounds)
    {
        CellIndex2D startCoordinates = GetCellIndex(topLeftBounds);
        CellIndex2D endCoordinates = GetCellIndex(bottomRightBounds);

        return collider.RegisteredHashBounds != (startCoordinates, endCoordinates);
    }

    public List<T> FindNearbyColliders(T collider, int radius = 0)
    {
        queryBucket.Clear();

        if (collider.RegisteredHashBounds != null)
        {
            (CellIndex2D, CellIndex2D) colliderHashBounds = ((CellIndex2D, CellIndex2D))collider.RegisteredHashBounds;

            int startX = Math.Max(0, colliderHashBounds.Item1.X - radius);
            int startY = Math.Max(0, colliderHashBounds.Item1.Y - radius);

            int endX = Math.Min(Width - 1, colliderHashBounds.Item2.X + radius);
            int endY = Math.Min(Height - 1, colliderHashBounds.Item2.Y + radius);

            int queryId = this.queryId++;

            for (int x0 = startX, x1 = endX; x0 <= x1; x0++)
            {
                for (int y0 = startY, y1 = endY; y0 <= y1; y0++)
                {
                    foreach (T coll in Grid[y0 * Width + x0])
                    {
                        if (coll.QueryId != queryId &&
                            !ReferenceEquals(coll, collider))
                        {
                            coll.QueryId = queryId;
                            queryBucket.Add(coll);
                        }
                    }
                }
            }
        }

        return queryBucket;
    }
}