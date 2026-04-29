// 0000
// 0001
// 0010
// 0011

// 3210 순
// 1000 = 8 --> Bottom만 뚫려있음

using System.Data;
using System.Numerics;

public enum Sides
{
    None = -1,
    Top,         // 0
    Left,       // 1
    Right,      // 2
    Bottom,     // 3
}
// TileTypes. Grass(15)=1, Tree(16)=2, Hills(17)=4, Mountains(18)=MAX(통과 불가), Towns(19)=1, Castle(20)=1, Monster(21)=1.
public class Tile
{
    public int id;
    public Tile[] adjacents = new Tile[4];
    public int autoTileId;
    public int fowTileId = 15;
    public bool isVisited = false;
    public bool CanMove => (autoTileId != (int)TileTypes.Empty && autoTileId != (int)TileTypes.Mountains);
    public Tile previous;
    public int Weight
    {
        get
        {
            int weight;
            switch (autoTileId)
            {
                case (int)TileTypes.Grass:
                case (int)TileTypes.Towns:
                case (int)TileTypes.Castle:
                case (int)TileTypes.Monster:
                    weight = 1;
                    break;
                case (int)TileTypes.Tree:
                    weight = 2;
                    break;
                case (int)TileTypes.Hills:
                    weight = 4;
                    break;
                case (int)TileTypes.Mountains:
                    weight = 10000;
                    break;
                case (int)TileTypes.Empty:
                    weight = 10000;
                    break;
                default:
                    weight = 1;
                    break;
            }
            return weight;
        }
    }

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
