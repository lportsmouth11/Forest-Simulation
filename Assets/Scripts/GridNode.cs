using UnityEngine;

public class GridNode
{
    public Vector2 WorldPosition;
    public bool IsWalkable;

    public int GCost;
    public int HCost;
    public int FCost => GCost + HCost;

    public GridNode Parent;

    public GridNode(Vector2 worldPosition, bool isWalkable)
    {
        WorldPosition = worldPosition;
        IsWalkable = isWalkable;
    }
}
