using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinding : MonoBehaviour
{
    public static AStarPathfinding Instance { get; private set; }

    [Header("Pathfinding Settings")]
    [SerializeField] private float maxSnapDistance = 1f;

    private void Awake()
    {
        Instance = this;
    }

    public List<Vector2> FindPath(Vector2 startPosition, Vector2 targetPosition)
    {
        if (GridManager.Instance == null)
        {
            return null;
        }

        GridNode[,] grid = GridManager.Instance.GetGrid();

        if (grid == null || grid.GetLength(0) < 2 || grid.GetLength(1) < 2)
        {
            return null;
        }

        GridNode startNode = GridManager.Instance.GetNodeFromWorldPosition(startPosition);
        GridNode targetNode = GridManager.Instance.GetNodeFromWorldPosition(targetPosition);

        if (!startNode.IsWalkable)
        {
            startNode = FindNearestWalkableNode(startPosition, grid);

            if (startNode == null)
            {
                return null;
            }
        }

        if (!targetNode.IsWalkable)
        {
            targetNode = FindNearestWalkableNode(targetPosition, grid);

            if (targetNode == null)
            {
                return null;
            }
        }

        if (startNode == targetNode)
        {
            return new List<Vector2> { targetNode.WorldPosition };
        }

        foreach (GridNode node in grid)
        {
            node.GCost = int.MaxValue;
            node.HCost = 0;
            node.Parent = null;
        }

        List<GridNode> openList = new List<GridNode>();
        HashSet<GridNode> closedList = new HashSet<GridNode>();

        startNode.GCost = 0;
        startNode.HCost = GetDistance(startNode, targetNode);

        openList.Add(startNode);

        while (openList.Count > 0)
        {
            GridNode currentNode = openList[0];

            foreach (GridNode node in openList)
            {
                if (node.FCost < currentNode.FCost ||
                    (node.FCost == currentNode.FCost && node.HCost < currentNode.HCost))
                {
                    currentNode = node;
                }
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode);

            if (currentNode == targetNode)
            {
                return RetracePath(startNode, targetNode);
            }

            foreach (GridNode neighbour in GetNeighbours(currentNode, grid))
            {
                if (!neighbour.IsWalkable || closedList.Contains(neighbour))
                {
                    continue;
                }

                int newMovementCost = currentNode.GCost + GetDistance(currentNode, neighbour);

                if (newMovementCost < neighbour.GCost)
                {
                    neighbour.GCost = newMovementCost;
                    neighbour.HCost = GetDistance(neighbour, targetNode);
                    neighbour.Parent = currentNode;

                    if (!openList.Contains(neighbour))
                    {
                        openList.Add(neighbour);
                    }
                }
            }
        }

        return null;
    }

    private GridNode FindNearestWalkableNode(Vector2 position, GridNode[,] grid)
    {
        GridNode nearestNode = null;
        float closestDistance = maxSnapDistance;

        foreach (GridNode node in grid)
        {
            if (!node.IsWalkable)
            {
                continue;
            }

            float distance = Vector2.Distance(position, node.WorldPosition);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestNode = node;
            }
        }

        return nearestNode;
    }

    private List<Vector2> RetracePath(GridNode startNode, GridNode endNode)
    {
        List<Vector2> path = new List<Vector2>();
        GridNode currentNode = endNode;

        while (currentNode != startNode)
        {
            if (currentNode.Parent == null)
            {
                return null;
            }

            path.Add(currentNode.WorldPosition);
            currentNode = currentNode.Parent;
        }

        path.Reverse();

        return path;
    }

    private List<GridNode> GetNeighbours(GridNode node, GridNode[,] grid)
    {
        List<GridNode> neighbours = new List<GridNode>();

        int nodeX = GetNodeIndexX(node, grid);
        int nodeY = GetNodeIndexY(node, grid);

        int gridSizeX = grid.GetLength(0);
        int gridSizeY = grid.GetLength(1);

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                {
                    continue;
                }

                int checkX = nodeX + x;
                int checkY = nodeY + y;

                if (checkX < 0 || checkX >= gridSizeX ||
                    checkY < 0 || checkY >= gridSizeY)
                {
                    continue;
                }

                if (x != 0 && y != 0)
                {
                    if (!grid[nodeX + x, nodeY].IsWalkable ||
                        !grid[nodeX, nodeY + y].IsWalkable)
                    {
                        continue;
                    }
                }

                neighbours.Add(grid[checkX, checkY]);
            }
        }

        return neighbours;
    }

    private int GetNodeIndexX(GridNode node, GridNode[,] grid)
    {
        float spacing = Vector2.Distance(
            grid[0, 0].WorldPosition,
            grid[1, 0].WorldPosition
        );

        return Mathf.Clamp(
            Mathf.RoundToInt((node.WorldPosition.x - grid[0, 0].WorldPosition.x) / spacing),
            0,
            grid.GetLength(0) - 1
        );
    }

    private int GetNodeIndexY(GridNode node, GridNode[,] grid)
    {
        float spacing = Vector2.Distance(
            grid[0, 0].WorldPosition,
            grid[0, 1].WorldPosition
        );

        return Mathf.Clamp(
            Mathf.RoundToInt((node.WorldPosition.y - grid[0, 0].WorldPosition.y) / spacing),
            0,
            grid.GetLength(1) - 1
        );
    }

    private int GetDistance(GridNode nodeA, GridNode nodeB)
    {
        float spacing = Vector2.Distance(
            GridManager.Instance.GetGrid()[0, 0].WorldPosition,
            GridManager.Instance.GetGrid()[1, 0].WorldPosition
        );

        int distanceX = Mathf.RoundToInt(
            Mathf.Abs(nodeA.WorldPosition.x - nodeB.WorldPosition.x) / spacing
        );

        int distanceY = Mathf.RoundToInt(
            Mathf.Abs(nodeA.WorldPosition.y - nodeB.WorldPosition.y) / spacing
        );

        if (distanceX > distanceY)
        {
            return 14 * distanceY + 10 * (distanceX - distanceY);
        }

        return 14 * distanceX + 10 * (distanceY - distanceX);
    }
}
