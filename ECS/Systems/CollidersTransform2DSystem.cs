using Arch.Core;
using EkosyzEng.Collision2D.ECS.Components;
using EkosyzEng.Core.ECS.Components;
using EkosyzEng.Core.Systems;
using EkosyzEng.Core.Transformation.ECS.Components;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EkosyzEng.Collision2D.ECS.Systems;

public class CollidersTransform2DSystem(World world, SpatialHash2D<Collider2D> spatialHash, IReadOnlyList<Collider2D> colliders) : BaseSystem
{
    private readonly QueryDescription queryDescription = new QueryDescription()
        .WithAll<Collider2DId, Transform2D>()
        .WithNone<Deactivated>();

    public World World { get; } = world ?? throw new ArgumentNullException(nameof(world));
    public SpatialHash2D<Collider2D> SpatialHash { get; } = spatialHash ?? throw new ArgumentNullException(nameof(spatialHash));
    public IReadOnlyList<Collider2D> Colliders { get; } = colliders ?? throw new ArgumentNullException(nameof(colliders));

    public override void Update()
    {
        Query query = World.Query(in queryDescription);

        foreach (ref Chunk chunk in query.GetChunkIterator())
        {
            var components = chunk.GetFirst<Collider2DId, Transform2D>();

            foreach (int entity in chunk)
            {
                ref Collider2DId collider2DId = ref Unsafe.Add(ref components.t0, entity);
                ref Transform2D transform = ref Unsafe.Add(ref components.t1, entity);

                Collider2D collider = Colliders[collider2DId.Value];
                collider.Scale = transform.Scale;
                collider.Position = transform.Position;
                collider.RecalculateBounds();
                SpatialHash.UpdateCollider(collider, collider.Min, collider.Max);
            }
        }
    }
}
