using System.Linq;
using UnityEngine;

public class Stage : MonoBehaviour
{
    public GameObject tilePerfabs;
    private GameObject[] tileObjs;
    public int mapWidth = 20;
    public int mapHeight = 20;

    [Range(0f, 0.9f)]
    public float erodePercent = 0.5f;
    [Range(0f, 0.1f)]
    public float lakePercent = 0.1f;
    [Range(0f, 0.1f)]
    public float treePercent = 0.1f;
    [Range(0f, 0.1f)]
    public float hillPercent = 0.1f;
    [Range(0f, 0.1f)]
    public float mountainPercent = 0.1f;
    [Range(0f, 0.1f)]
    public float townPercent = 0.1f;
    [Range(0f, 0.1f)]
    public float monsterPercent = 0.1f;

    public int erodeIterations = 2;
    public Vector2 tileSize = new Vector2(16, 16);
    public Sprite[] islandSprites;
    public Sprite[] fowSprites;
    private Map map;
    public Map Map => map;
    public int preTileId;

    public PlayerMovement playerPrefab;
    public PlayerMovement player;
    public int radius = 2;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ResetStage();
        }
        
        if (tileObjs != null && tileObjs.Length != 0)
        {
            int tileId = ScreenPosToTileId(Input.mousePosition);
            if (tileId != -1 && tileId != preTileId)
            {
                tileObjs[tileId].GetComponent<SpriteRenderer>().color = Color.green;
                if (preTileId >= 0 && preTileId < tileObjs.Length)
                {
                    tileObjs[preTileId].GetComponent<SpriteRenderer>().color = Color.white;
                    
                }
                preTileId = tileId;
            }
        }
    }

    private void ResetStage()
    {
        map = new Map();
        map.Init(mapHeight, mapWidth);
        map.CreateIsland(erodePercent, erodeIterations, lakePercent, treePercent, hillPercent, mountainPercent, townPercent, monsterPercent);
        CreateGrid();
        CreatePlayer();
    }

    private void CreatePlayer()
    {
        if (player != null)
        {
            Destroy(player.gameObject);
        }
        player = Instantiate(playerPrefab);
        player.MoveTo(map.startTile.id);
        player.LightingTile();
    }

    private void CreateGrid()
    {
        if (tileObjs != null)
        {
            foreach (var tile in tileObjs)
            {
                Destroy(tile.gameObject);
            }
        }
        tileObjs = new GameObject[mapWidth * mapHeight];

        var position = new Vector3(-(mapWidth * tileSize.x) / 2, (mapHeight * tileSize.y) / 2, 0);

        for (int i = 0; i < mapHeight; i++)
        {
            for (int j = 0; j < mapWidth; j++)
            {
                var tileId = i * mapWidth + j;
                var newGo = Instantiate(tilePerfabs, transform);

                newGo.transform.position = position;
                position.x += tileSize.x;

                tileObjs[tileId] = newGo;
                DecorateTile(tileId);
            }

            position.x = -(mapWidth * tileSize.x) / 2;
            position.y -= tileSize.y;
        }
    }

    public void DecorateTile(int tileId)
    {
        var tile = map.tiles[tileId];
        var tileGo = tileObjs[tileId];
        var ren = tileGo.GetComponent<SpriteRenderer>();
        
        if (tile.isVisited)
        {
            if (tile.autoTileId != (int)TileTypes.Empty)
            {
                ren.sprite = islandSprites[tile.autoTileId];
            }
            else
            {
                ren.sprite = null;
            }
        }
        else if (!tile.isVisited)
        {
            tile.UpdateFowTileId();
            ren.sprite = fowSprites[tile.fowTileId];
        }
    }
    public int ScreenPosToTileId(Vector3 screenPos)
    {
        var cam = Camera.main;
        screenPos.z = -cam.transform.position.z;  // 카메라에서 z=0 평면까지의 거리
        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);
        return WorldPosToTileId(worldPos);
    }

    public int WorldPosToTileId(Vector3 worldPos)
    {
        int col = Mathf.RoundToInt((worldPos.x + mapWidth * tileSize.x / 2f) / tileSize.x);
        int row = Mathf.RoundToInt((mapHeight * tileSize.y / 2f - worldPos.y) / tileSize.y);

        if (col < 0 || col >= mapWidth || row < 0 || row >= mapHeight)
            return -1;

        return row * mapWidth + col;
    }

    public Vector3 GetTilePos(int y, int x) => new Vector3(-(mapWidth * tileSize.x) / 2, (mapHeight * tileSize.y) / 2, 0) + new Vector3(x * tileSize.x, -y * tileSize.y);
    public Vector3 GetTilePos(int tileId) => GetTilePos(tileId / mapWidth, tileId % mapWidth);

    public void Visit(int tileId)
    {
        map.tiles[tileId].isVisited = true;
    }
}
