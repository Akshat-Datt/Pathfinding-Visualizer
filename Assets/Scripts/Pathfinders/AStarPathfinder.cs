using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Priority_Queue; // If using BlueRaja's library

public class AStarPathfinder {
    private GridManager gridManager;

    public AStarPathfinder(GridManager gridManager) {
        this.gridManager = gridManager;
    }

    public void StartAStar(Node startNode, Node targetNode, MonoBehaviour host) {
        host.StartCoroutine(AStarRoutine(startNode, targetNode));
    }

    private IEnumerator AStarRoutine(Node startNode, Node targetNode) {
        foreach (Node node in gridManager.grid) {
            node.actualCost = float.MaxValue;
            node.estimatedCost = 0;
            node.cameFrom = null;
        }

        var openSet = new SimplePriorityQueue<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        startNode.actualCost = 0;
        startNode.estimatedCost = GetHeuristic(startNode, targetNode);
        openSet.Enqueue(startNode, startNode.totalCost);

        bool pathFound = false;

        while (openSet.Count > 0) {
            Node current = openSet.Dequeue();

            if (current == targetNode) {
                pathFound = true;
                break;
            }

            closedSet.Add(current);

            if (current != startNode && current != targetNode)
                gridManager.GetTileController(current.Position).SetColor(Color.yellow);

            yield return new WaitForSeconds(0.03f);

            foreach (Node neighbor in gridManager.GetNeighbors(current)) {
                if (!neighbor.IsWalkable || closedSet.Contains(neighbor)) continue;

                float tentativeactualCost = current.actualCost + neighbor.terrainCost;

                if (tentativeactualCost < neighbor.actualCost) {
                    neighbor.cameFrom = current;
                    neighbor.actualCost = tentativeactualCost;
                    neighbor.estimatedCost = GetHeuristic(neighbor, targetNode);

                    if (openSet.Contains(neighbor)) {
                        openSet.UpdatePriority(neighbor, neighbor.totalCost);
                    } else {
                        openSet.Enqueue(neighbor, neighbor.totalCost);
                    }
                }
            }
        }

        if (pathFound) {
            yield return HighlightPathRoutine(targetNode);
        } else {
            Debug.LogWarning("No path found.");
        }
    }

    private float GetHeuristic(Node a, Node b) {
        return Mathf.Abs(a.Position.x - b.Position.x) + Mathf.Abs(a.Position.y - b.Position.y); // Manhattan
    }

    private IEnumerator HighlightPathRoutine(Node endNode) {
        Node current = endNode.cameFrom;

        while (current != null && current != gridManager.startNode) {
            gridManager.GetTileController(current.Position).SetColor(Color.cyan);
            yield return new WaitForSeconds(0.05f);
            current = current.cameFrom;
        }
    }
}
