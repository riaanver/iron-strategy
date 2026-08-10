using UnityEngine;

public class GridVisualizer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GymGrid gymGrid;
    [SerializeField] private GameObject tilePrefab;

    [Header("Tiles")]
    [SerializeField] private Material lightTileMaterial;
    [SerializeField] private Material darkTileMaterial;

    private GameObject[,] tileObjects;

    private void Start()
    {
        CreateVisualGrid();
    }

    private void CreateVisualGrid()
    {
        if (gymGrid == null || tilePrefab == null)
        {
            Debug.LogError(
                "GridVisualizer requires a GymGrid and tile prefab.",
                this
            );

            return;
        }

        tileObjects = new GameObject[gymGrid.Width, gymGrid.Height];

        for (int x = 0; x < gymGrid.Width; x++)
        {
            for (int y = 0; y < gymGrid.Height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);
                Vector3 worldPosition =
                    gymGrid.GridToWorldPosition(coordinates);

                GameObject newTile = Instantiate(
                    tilePrefab,
                    worldPosition,
                    Quaternion.identity,
                    transform
                );

                newTile.name = $"Tile ({x}, {y})";
                tileObjects[x, y] = newTile;

                Renderer tileRenderer = newTile.GetComponent<Renderer>();

                if (tileRenderer != null)
                {
                    bool useLightMaterial = (x + y) % 2 == 0;

                    tileRenderer.material = useLightMaterial
                        ? lightTileMaterial
                        : darkTileMaterial;
                }
            }
        }
    }

    public GameObject GetTileObject(Vector2Int coordinates)
    {
        if (!gymGrid.IsInsideGrid(coordinates))
        {
            return null;
        }

        return tileObjects[coordinates.x, coordinates.y];
    }
}