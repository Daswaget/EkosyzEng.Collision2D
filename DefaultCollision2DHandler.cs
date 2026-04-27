namespace EkosyzEng.Collision2D;

public sealed class DefaultCollision2DHandler : ICollision2DHandler
{
    public static readonly DefaultCollision2DHandler Shared = new();

    public void OnCollisionStay(Collider2D collider) { }

    public void OnCollisionEnter(Collider2D collider) { }

    public void OnCollisionExit(Collider2D collider) { }
}
