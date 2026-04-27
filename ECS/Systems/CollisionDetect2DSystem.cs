using EkosyzEng.Core.Systems;
using System;

namespace EkosyzEng.Collision2D.ECS.Systems;

public class CollisionDetect2DSystem(SpatialHash2D<Collider2D> spatialHash, CollisionLayer2D collisionLayer) : BaseSystem
{
    public SpatialHash2D<Collider2D> SpatialHash { get; } = spatialHash ?? throw new ArgumentNullException(nameof(spatialHash));
    public CollisionLayer2D CollisionLayer { get; } = collisionLayer ?? throw new ArgumentNullException(nameof(collisionLayer));

    public override void Update()
    {
        foreach (Collider2D collider in CollisionLayer.Colliders)
        {
            if (collider.IsEnabled)
            {
                foreach (Collider2D nearbyCollider in SpatialHash.FindNearbyColliders(collider))
                {
                    if (collider.UniqueId < nearbyCollider.UniqueId &&
                        CollisionLayer.LayerMaskMatrix.CanCollide(collider.LayerMask, nearbyCollider.LayerMask) &&
                        nearbyCollider.IsEnabled &&
                        (collider.IsCollisionInitiator || nearbyCollider.IsCollisionInitiator))
                    {
                        collider.CheckCollisionsDoubleSided(nearbyCollider);
                    }
                }
            }
        }

        foreach (Collider2D collider in CollisionLayer.Colliders)
        {
            if (collider.IsEnabled)
            {
                collider.ProcessStepCollisions();
            }
        }
    }
}