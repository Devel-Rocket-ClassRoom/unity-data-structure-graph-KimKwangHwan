using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public enum TileTypes
{
    Empty = -1,
    // 0~14 해안선
    Grass = 15,
    Tree,
    Hills,
    Mountains,
    Towns,
    Castle,
    Monster
}

public class Map
{
    public int rows = 0;
    public int cols = 0;
    public Tile[] tiles;
    public Tile[] CoastTiles => tiles.Where(t => t.autoTileId >= 0 && t.autoTileId < (int)TileTypes.Grass).ToArray();
    public Tile[] LandTiles => tiles.Where(t => t.autoTileId == (int)TileTypes.Grass).ToArray();

    public Tile startTile;
    public Tile castleTile;

    public void Init(int rows, int cols)
    {
        this.rows = rows;
        this.cols = cols;

        tiles = new Tile[rows * cols];

        for (int i = 0; i < tiles.Length; i++)
        {
            tiles[i] = new Tile();
            tiles[i].id = i;
        }

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int index = r * cols + c;

                if (r + 1 < rows)
                {
                    tiles[index].adjacents[(int)Sides.Bottom] = tiles[index + cols];
                }
                if (c + 1 < cols)
                {
                    tiles[index].adjacents[(int)Sides.Right] = tiles[index + 1];
                }
                if (c - 1 >= 0)
                {
                    tiles[index].adjacents[(int)Sides.Left] = tiles[index - 1];
                }
                if (r - 1 >= 0)
                {
                    tiles[index].adjacents[(int)Sides.Top] = tiles[index - cols];
                }
                
            }
        }

        for (int i = 0; i < tiles.Length; ++i)
        {
            tiles[i].UpdateAutoTileId();
        }
    }

    public void ShuffleTiles(Tile[] tiles)
    {
        for (int i = tiles.Length - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            (tiles[rand], tiles[i]) = (tiles[i], tiles[rand]); // Swap
        }
    }

    public void DecorateTiles(Tile[] tiles, float percent, TileTypes tileType)
    {
        ShuffleTiles(tiles);
        int total = Mathf.FloorToInt(tiles.Length * percent);

        for (int i = 0; i < total; i++)
        {
            if (tileType == TileTypes.Empty)
            {
                tiles[i].ClearAdjacents();
            }
            tiles[i].autoTileId = (int)tileType;
        }
    }

    public bool CreateIsland(
        float erodePercent,
        int erodeIterations,
        float lakePercent, 
        float treePercent, 
        float hillPercent, 
        float mountainPercent, 
        float townPercent, 
        float monsterPercent)
    {
        DecorateTiles(LandTiles, treePercent, TileTypes.Empty);
        for (int i = 0; i < erodeIterations; i++)
        {
            DecorateTiles(CoastTiles, erodePercent, TileTypes.Empty);
        }
        DecorateTiles(LandTiles, lakePercent, TileTypes.Grass);
        DecorateTiles(LandTiles, hillPercent, TileTypes.Hills);
        DecorateTiles(LandTiles, mountainPercent, TileTypes.Mountains);
        DecorateTiles(LandTiles, townPercent, TileTypes.Towns);
        DecorateTiles(LandTiles, monsterPercent, TileTypes.Monster);

        var towns = tiles.Where(x => x.autoTileId == (int)TileTypes.Towns).ToArray();
        ShuffleTiles(towns);
        castleTile = towns[0];
        castleTile.autoTileId = (int)TileTypes.Castle;

        startTile = towns[1];

        return true;
    }
    private int Heuristic(Tile a, Tile b)
    {
        int ax = a.id % cols;
        int ay = a.id / cols;

        int bx = b.id % cols;
        int by = b.id / cols;

        return Mathf.Abs(ax - bx) + Mathf.Abs(ay - by);
    }
    private void ResetPrevious()
    {
        for (int i = 0; i < rows * cols; i++)
        {
            tiles[i].previous = null;
        }
    }
    public List<Tile> GetMovePath(int _startId, int _endId)
    {
        return GetMovePath(tiles[_startId], tiles[_endId]);
    }
    public List<Tile> GetMovePath(Tile _startTile, Tile _endTile)
    {
        List<Tile> path = new List<Tile>();
        if (_startTile == _endTile) return path;
        if (_endTile.autoTileId == (int)TileTypes.Empty) return path;
        if (!_endTile.CanMove) return path;
        
        ResetPrevious();
        var pq = new PriorityQueue<Tile, int>(Comparer<int>.Default);
        var visited = new HashSet<Tile>();

        path.Clear();

        int[] dist = new int[rows * cols];

        for (int i = 0; i < dist.Length; i++)
        {
            dist[i] = int.MaxValue;
        }
        dist[_startTile.id] = 0;
        pq.Enqueue(_startTile, dist[_startTile.id] + Heuristic(_startTile, _endTile));
        
        while(pq.Count > 0)
        {
            var currentTile = pq.Dequeue();
            if (!visited.Add(currentTile)) continue;

            if (ReferenceEquals(currentTile, _endTile))
            {
                var preTile = currentTile;
                path.Add(preTile);
                while(preTile.previous != null)
                {
                    path.Add(preTile.previous);
                    preTile = preTile.previous;
                }
                path.Reverse();
                break;
            }

            for (int i = 0; i < currentTile.adjacents.Length; i++)
            {
                var next = currentTile.adjacents[i];
                if (next == null || !next.CanMove) continue;
                if (visited.Contains(next)) continue;
                if (next == null || !next.CanMove) continue;

                int newDist = dist[currentTile.id] + next.Weight;
                if (newDist < dist[next.id])
                {
                    dist[next.id] = newDist;
                    next.previous = currentTile;
                    pq.Enqueue(next, newDist + Heuristic(next, _endTile));
                }
            }
        }

        return path;
    }
}
