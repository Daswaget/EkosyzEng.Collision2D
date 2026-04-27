namespace EkosyzEng.Collision2D;

public interface ISpatialHashable2D
{
    public (CellIndex2D, CellIndex2D)? RegisteredHashBounds { get; set; }
    public int QueryId { get; set; }
}
