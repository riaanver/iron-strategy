using UnityEngine;

public class GridNode
{
    // (X, Y) on gym floor matrix
    public Vector2Int Coordinates { get; private set;}

    // Walkable or blocked?
    public bool IsWalkable { get; set; }

    // gym equipment
    public IGridInteractable Interactable { get; set; }

    // Tile Constructor
    public GridNode(int x, int y, bool isWalkable = true)
    {
        Coordinates = new Vector2Int(x, y);
        IsWalkable = isWalkable;
    }
}
