using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int width = 6;
    public int height = 6;
    public GameObject cellPrefab;
    public Transform gridParent;
    public float spacing = 1.1f;
    public bool[,] grid;
    public float cellSize = 0.58f;


    void Start()
    {
        CreateGrid();
        CenterCamera();
    }

    void CreateGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject cell = Instantiate(cellPrefab, gridParent);
                cell.transform.localPosition = new Vector3(x * spacing, y * spacing, 0);

                Cell cellScript = cell.GetComponent<Cell>();
                cellScript.gridPos = new Vector2Int(x, y);
            }
        }
    }
    void CenterCamera()
    {
        float gridWidth = width * spacing;
        float gridHeight = height * spacing;

        // Grid ortasýný hedef al
        Vector3 gridCenter = new Vector3(gridWidth / 2f - spacing / 2f, gridHeight / 2f - spacing / 2f, 0);
        Camera.main.transform.position = new Vector3(gridCenter.x, gridCenter.y, -10f);

        // Ortho size hesaplama (dikey odaklý ekran için)
        float screenAspect = (float)Screen.width / Screen.height;
        float orthoSize = gridHeight / 2f + 1f;

        float cameraWidth = orthoSize * screenAspect;
        if (cameraWidth < gridWidth / 2f + 1f)
            orthoSize = (gridWidth / screenAspect) / 2f + 1f;

        Camera.main.orthographicSize = orthoSize;
    }
    void Awake() => grid = new bool[width, height];

    public bool IsValidCell(int x, int y) =>
        x >= 0 && x < width && y >= 0 && y < height;

    public bool IsOccupied(int x, int y) => grid[x, y];

    public void SetOccupied(int x, int y, bool occupied) => grid[x, y] = occupied;
}
