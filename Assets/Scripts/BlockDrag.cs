using UnityEngine;

public class BlockDrag : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private Vector3 originalPosition;

    void OnMouseDown()
    {
        isDragging = true;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - new Vector3(mouseWorld.x, mouseWorld.y, 0f);
        originalPosition = transform.position; 
    }


    void OnMouseDrag()
    {
        if (!isDragging) return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 newPos = new Vector3(mouseWorld.x, mouseWorld.y, 0f) + offset;
        transform.position = newPos;
    }

    void OnMouseUp()
    {
        isDragging = false;

        // Grid'e yerleþtirme kontrolü burada yapýlýr
        TrySnapToGrid();
    }

    void TrySnapToGrid()
    {
        GridManager grid = FindObjectOfType<GridManager>();
        Vector3 blockPos = transform.position;
        BlockPiece bp = GetComponent<BlockPiece>();

        Vector2 pivotOffset = bp.GetPivotOffset();

        int gridX = Mathf.RoundToInt((blockPos.x - pivotOffset.x * grid.cellSize) / grid.cellSize);
        int gridY = Mathf.RoundToInt((blockPos.y - pivotOffset.y * grid.cellSize) / grid.cellSize);

        bool canPlace = true;

        foreach (Vector2Int offset in bp.shapePositions)
        {
            int x = gridX + offset.x;
            int y = gridY + offset.y;

            Debug.Log($"Trying cell ({x},{y})");

            if (!grid.IsValidCell(x, y) || grid.IsOccupied(x, y))
            {
                Debug.LogWarning($"Invalid cell at {x},{y}");
                canPlace = false;
                break;
            }
        }

        if (canPlace)
        {
            foreach (Vector2Int offset in bp.shapePositions)
            {
                int x = gridX + offset.x;
                int y = gridY + offset.y;
                grid.SetOccupied(x, y, true);
            }

            Vector3 snappedPos = new Vector3(gridX * grid.cellSize, gridY * grid.cellSize, 0f);
            transform.position = snappedPos;
            transform.localScale = Vector3.one * 1.7f;
        }
        else
        {
            Debug.Log("Placement failed. Reverting position.");
            transform.position = originalPosition;
        }
    }


}
