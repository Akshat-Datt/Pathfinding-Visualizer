using System;
using UnityEngine;

public class TileCollider : MonoBehaviour
{
    public Node node;
    private SpriteRenderer individualRenderer;
    public Color startColor = Color.red;
    public Color targetColor = Color.green;
    public Color obstacleColor = Color.grey;
    private GridManager.PlacementMode mode;
    private Vector2Int mousePosition;

    void Start()
    {
        UIController.Instance.OnModeChanged += UIController_OnModeChanged;
        individualRenderer = GetComponent<SpriteRenderer>();
    }

    private void UIController_OnModeChanged(object sender, EventArgs e)
    {
        mode = GridManager.Instance.currentplacementMode;
    }

    void OnMouseDown()
    {
        mousePosition = MouseHandler.Instance.NodePosition();
        NodeIdentifier();
    }

    void NodeIdentifier()
    {
        switch (mode)
        {
            case GridManager.PlacementMode.Start:
                if (GridManager.Instance.startNode == null)
                {
                    node.SetType(NodeType.Start);
                    GridManager.Instance.startNode = node;
                    UpdateVisual();
                }
                break;

            case GridManager.PlacementMode.Target:
                if (GridManager.Instance.targetNode == null)
                {
                    node.SetType(NodeType.Target);
                    GridManager.Instance.targetNode = node;
                    UpdateVisual();
                }
                break;

            case GridManager.PlacementMode.Obstacle:
                node.SetType(NodeType.Obstacle);
                UpdateVisual();
                break;

            case GridManager.PlacementMode.Road:
                node.SetType(NodeType.Road);
                UpdateVisual();
                break;

            case GridManager.PlacementMode.Mud:
                node.SetType(NodeType.Mud);
                UpdateVisual();
                break;

            case GridManager.PlacementMode.Hill:
                node.SetType(NodeType.Hill);
                UpdateVisual();
                break;
        }
    }


    public void SetColor(Color color)
    {
        individualRenderer.color = color;
    }

    public void UpdateVisual()
    {
        switch (node.Type)
        {
            case NodeType.Start:
                individualRenderer.color = startColor;
                break;
            case NodeType.Target:
                individualRenderer.color = targetColor;
                break;
            case NodeType.Obstacle:
                individualRenderer.color = obstacleColor;
                break;
            case NodeType.Road:
                individualRenderer.color = Color.black;
                break;
            case NodeType.Mud:
                individualRenderer.color = new Color(0.5f, 0.3f, 0.1f);
                break;
            case NodeType.Hill:
                individualRenderer.color = new Color(0.4f, 0.8f, 0.4f);
                break;
            default:
                individualRenderer.color = Color.white;
                break;
        }
    }

}
