// 0000
// 0001
// 0010
// 0011

// 3210 순
// 1000 = 8 --> Bottom만 뚫려있음

using System.Numerics;

public enum Sides
{
    None = -1,
    Top,         // 0
    Left,       // 1
    Right,      // 2
    Bottom,     // 3
}

public class Tile
{
    public int id;
    public Tile[] adjacents = new Tile[4];
    public int autoTileId;
    public int fowTileId = 15;
    public bool isVisited = false;

    public bool CanMove => autoTileId != (int)TileTypes.Empty;
    public void UpdateAutoTileId()
    {
        autoTileId = 0;
        for (int i = 0; i < adjacents.Length; i++)
        {
            if (adjacents[i] != null)
            {
                // 1000 0
                // 0100 1
                // 0010 2
                // 0001 3

                // null이 아닌 경우 각 자리에 1이 채워짐
                // 0과 3이 null이 아닐 때, 1001
                
                autoTileId |= 1 << i;
            }
        }
    }
    public void UpdateFowTileId()
    {
        fowTileId = 0;
        for (int i = 0; i < adjacents.Length; i++)
        {
            if (adjacents[i] == null || !adjacents[i].isVisited)
            {
                fowTileId |= 1 << i;
            }
        }
    }
    public void RemoveAdjacents(Tile tile)
    {
        for (int i = 0; i < adjacents.Length; i++)
        {
            if (adjacents[i] == null)
                continue;
            if (adjacents[i].id == tile.id) // if (adjacents[i]?.id == tile.id)
            {
                adjacents[i] = null;
                UpdateAutoTileId();
                break;
            }
        }
    }

    public void ClearAdjacents()
    {
        for (int i = 0; i < adjacents.Length; i++)
        {
            if (adjacents[i] == null)
                continue;
            
            adjacents[i].RemoveAdjacents(this);
            adjacents[i] = null;
        }
        UpdateAutoTileId();
    }
}
