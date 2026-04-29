using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Stage stage;
    private Animator animator;
    private int currentTileId;
    private int selectTileId;
    private int? pendingTileId = null;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.speed = 0f;
        var findGo = GameObject.FindWithTag("Stage");
        stage = findGo.GetComponent<Stage>();
    }

    [SerializeField] private float moveDuration = 0.3f; // 타일 한 칸 이동에 걸리는 시간
    private bool isMoving = false;
    private Coroutine moveRoutine;
    private Coroutine clickRoutine;

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            int tileId = stage.ScreenPosToTileId(Input.mousePosition);
            if (tileId != selectTileId)
            {
                selectTileId = tileId;
                MoveToSmoothbyMouseClick(selectTileId);
            }
        }
        if (isMoving) return;

        var direction = Sides.None;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            direction = Sides.Top;
        }
        else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            direction = Sides.Bottom;
        }
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            direction = Sides.Right;
        }
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            direction = Sides.Left;
        }
        
        
        if (direction != Sides.None)
        {
            var targetTile = stage.Map.tiles[currentTileId].adjacents[(int)direction];
            if (targetTile != null && targetTile.CanMove)
                MoveToSmooth(targetTile.id);
            LightingTile();
        }
    }

    public void MoveToSmooth(int tileId)
    {
        currentTileId = tileId;
        if (moveRoutine != null) StopCoroutine(moveRoutine);
        moveRoutine = StartCoroutine(MoveRoutine(stage.GetTilePos(currentTileId)));
    }
    public void MoveToSmoothbyMouseClick(int tileId)
    {
        pendingTileId = tileId;
        // if (clickRoutine != null)
        // {
        //     StopCoroutine(clickRoutine);
        // }
        if (clickRoutine == null)
            clickRoutine = StartCoroutine(MoveMouseClickRoutine(tileId));
    }

    public IEnumerator MoveMouseClickRoutine(int tileId)
    {
        while (pendingTileId.HasValue)
        {
            int target = pendingTileId.Value;
            var path = stage.Map.GetMovePath(currentTileId, target);

            foreach (var tile in path)
            {
                if (tile.id == currentTileId) continue;

                yield return MoveRoutine(stage.GetTilePos(tile.id));
                currentTileId = tile.id;
                LightingTile();

                if (pendingTileId.Value != target)
                    break;
            }

            if (pendingTileId.HasValue && pendingTileId.Value == target)
                pendingTileId = null;
        }

        clickRoutine = null;
    
    }

    public void MoveTo(int tileId)
    {
        currentTileId = tileId;
        transform.position = stage.GetTilePos(currentTileId);
    }

    private IEnumerator MoveRoutine(Vector3 targetPos)
    {
        isMoving = true;
        animator.speed = 1f;
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;
        animator.speed = 0f;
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
