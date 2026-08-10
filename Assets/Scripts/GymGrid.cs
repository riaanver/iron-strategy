using UnityEngine;

public class GymGrid : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField, Min(1)] private int width = 8;
    [SerializeField, Min(1)] private int height = 8;
    [SerializeField, Min(0.1f)] private float cellSize = 1f;

    private GridNode[,] gridMatrix;

    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;

    private void Awake()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        gridMatrix = new GridNode[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                gridMatrix[x, y] = new GridNode(x, y);
            }
        }
    }

    public bool IsInsideGrid(Vector2Int coordinates)
    {
        return coordinates.x >= 0 &&
               coordinates.x < width &&
               coordinates.y >= 0 &&
               coordinates.y < height;
    }

    public GridNode GetNode(Vector2Int coordinates)
    {
        if (!IsInsideGrid(coordinates))
        {
            return null;
        }

        return gridMatrix[coordinates.x, coordinates.y];
    }

    public Vector3 GridToWorldPosition(Vector2Int coordinates)
    {
        return transform.position + new Vector3(
            coordinates.x * cellSize,
            0f,
            coordinates.y * cellSize
        );
    }
}