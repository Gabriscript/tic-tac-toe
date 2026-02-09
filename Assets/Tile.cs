using UnityEngine;

public class Tile : MonoBehaviour
{
    public int row;
    public int col;
    private GeneratorManager manager;

    public void Setup(int r, int c, GeneratorManager m)
    {
        row = r;
        col = c;
        manager = m;
    }

    void OnMouseDown()
    {
        if ( manager != null )
            manager.OnTileClick(this);
    }
}
