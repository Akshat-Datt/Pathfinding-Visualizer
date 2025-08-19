using UnityEngine;

public class Node
{
    public Vector2Int Position;
    public bool IsWalkable = true;
    public float terrainCost = 1f;
    public NodeType Type = NodeType.Empty;

    public Node cameFrom;
    public float actualCost = float.MaxValue;
    public float estimatedCost = 0;
    public float totalCost => actualCost + estimatedCost;

    public Node(Vector2Int pos)
    {
        Position = pos;
    }

    public void SetType(NodeType type) {
    Type = type;

    switch (type) {
        case NodeType.Obstacle:
            IsWalkable = false;
            terrainCost = Mathf.Infinity;
            break;

        case NodeType.Road:
            IsWalkable = true;
            terrainCost = 2f;
            break;

        case NodeType.Mud:
            IsWalkable = true;
            terrainCost = 3f;
            break;

        case NodeType.Hill:
            IsWalkable = true;
            terrainCost = 5f;
            break;

        default: // Start, Target, Empty, etc.
            IsWalkable = true;
            terrainCost = 1f;
            break;
    }
}

}
