using Unity.Burst.Intrinsics;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Stage stage;
    private Animator animator;
    private int currentTileId;
    private float moveTimer = 0f;
    private float moveInterval = 0.2f;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.speed = 0f;
        var findGo = GameObject.FindWithTag("Stage");
        stage = findGo.GetComponent<Stage>();
    }

    private void Update()
    {
        // var h = Input.GetAxisRaw("Horizontal");
        // var v = Input.GetAxisRaw("Vertical");

        var direction = Sides.None;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            moveTimer = moveInterval;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            moveTimer = moveInterval;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            moveTimer = moveInterval;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            moveTimer = moveInterval;
        }

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            direction = Sides.Top;
            moveTimer += Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            direction = Sides.Bottom;
            moveTimer += Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            direction = Sides.Right;
            moveTimer += Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            direction = Sides.Left;
            moveTimer += Time.deltaTime;
        }
        else
        {
            moveTimer = 0f;
        }

        if (moveTimer > moveInterval && direction != Sides.None)
        {
            var targetTile = stage.Map.tiles[currentTileId].adjacents[(int)direction];
            if (targetTile != null && targetTile.CanMove)
                MoveTo(targetTile.id);
            moveTimer = 0f;
            LightingTile();
        }
    }
    
    public void MoveTo(int tileId)
    {
        currentTileId = tileId;
        transform.position = stage.GetTilePos(currentTileId);
    }

    public void LightingTile()
    {
        int currentRow = currentTileId / stage.mapWidth;
        int currentCol = currentTileId % stage.mapWidth;

        for (int i = -stage.radius; i <= stage.radius; i++)
        {
            for (int j = -stage.radius; j <= stage.radius; j++)
            {
                int row = currentRow + i;
                int col = currentCol + j;

                if (row < 0 || row >= stage.mapHeight) continue;
                if (col < 0 || col >= stage.mapWidth)  continue;

                int tileId = row * stage.mapWidth + col;
                stage.Visit(tileId);
                stage.DecorateTile(tileId);
            }
        }
        int radius = stage.radius + 1;
        for (int i = -radius; i <= radius; i++)
        {
            for (int j = -radius ; j <= radius; j++)
            {
                if (Mathf.Abs(i) != radius && Mathf.Abs(j) != radius) continue;
                int row = currentRow + i;
                int col = currentCol + j;

                if (row < 0 || row >= stage.mapHeight) continue;
                if (col < 0 || col >= stage.mapWidth)  continue;

                int tileId = row * stage.mapWidth + col;
                stage.DecorateTile(tileId);
            }
        }
    }
}
