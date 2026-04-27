namespace EkosyzEng.Collision2D;

public interface ICollision2DHandler
{
    public void OnCollisionStay(Collider2D collider);
    public void OnCollisionEnter(Collider2D collider);
    public void OnCollisionExit(Collider2D collider);
}
