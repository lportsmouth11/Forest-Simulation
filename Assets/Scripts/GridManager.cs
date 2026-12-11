using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Settings")]
    [SerializeField] private Vector2 gridWorldSize = new Vector2(23f, 12f);
    [SerializeField] private float nodeRadius = 0.15f;

    [Header("Obstacles")]
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float agentClearance = 0.35f;

    private GridNode[,] grid;

    private float nodeDiameter;
    private int gridSizeX;
    private int gridSizeY;

    private void Awake()
    {
        Instance = this;

        nodeDiameter = nodeRadius * 2f;

        gridSizeX = Mathf.Max(2, Mathf.FloorToInt(gridWorldSize.x / nodeDiameter));
        gridSizeY = Mathf.Max(2, Mathf.FloorToInt(gridWorldSize.y / nodeDiameter));

        CreateGrid();
    }

    private void CreateGrid()
    {
        grid = new GridNode[gridSizeX, gridSizeY];

        Vector2 actualGridSize = new Vector2(
            gridSizeX * nodeDiameter,
            gridSizeY * nodeDiameter
        );

        Vector2 worldBottomLeft = (Vector2)transform.position -
                                  Vector2.right * actualGridSize.x / 2f -
                                  Vector2.up * actualGridSize.y / 2f;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector2 worldPoint = worldBottomLeft +
                                     Vector2.right * (x * nodeDiameter + nodeRadius) +
                                     Vector2.up * (y * nodeDiameter + nodeRadius);

                float checkRadius = nodeRadius + agentClearance;

                bool walkable = !Physics2D.OverlapCircle(
                    worldPoint,
                    checkRadius,
                    obstacleLayer
                );

                grid[x, y] = new GridNode(worldPoint, walkable);
            }
        }
    }

    public GridNode GetNodeFromWorldPosition(Vector2 worldPosition)
    {
        int x = Mathf.RoundToInt(
            (worldPosition.x - grid[0, 0].WorldPosition.x) / nodeDiameter
        );

        int y = Mathf.RoundToInt(
            (worldPosition.y - grid[0, 0].WorldPosition.y) / nodeDiameter
        );

        x = Mathf.Clamp(x, 0, gridSizeX - 1);
        y = Mathf.Clamp(y, 0, gridSizeY - 1);

        return grid[x, y];
    }

    public GridNode[,] GetGrid()
    {
        return grid;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, gridWorldSize);

        if (grid == null)
        {
            return;
        }

        foreach (GridNode node in grid)
        {
            Gizmos.color = node.IsWalkable ? Color.white : Color.red;
            Gizmos.DrawCube(
                node.WorldPosition,
                Vector3.one * (nodeDiameter - 0.05f)
            );
        }
    }
}
