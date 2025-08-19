using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Priority_Queue;

public class DijkstraPathfinder {
    private GridManager gridManager;

    public DijkstraPathfinder(GridManager gridManager) {
        this.gridManager = gridManager;
    }

    public void StartDijkstra(Node startNode, Node targetNode, MonoBehaviour host) {
        host.StartCoroutine(DijkstraRoutine(startNode, targetNode));
    }

    private IEnumerator DijkstraRoutine(Node startNode, Node targetNode) {
        // Reset all node data
        foreach (Node node in gridManager.grid) {
            node.actualCost = float.MaxValue;
            node.cameFrom = null;
        }

        // Priority Queue using SortedSet or Min-Heap
        var openSet = new SimplePriorityQueue<Node>();
        startNode.actualCost = 0;
        openSet.Enqueue(startNode, startNode.actualCost);

        HashSet<Node> visited = new HashSet<Node>();
        bool pathFound = false;

        while (openSet.Count > 0) {
            Node current = openSet.Dequeue();

            if (current == targetNode) {
                pathFound = true;
                break;
            }

            visited.Add(current);

            if (current != startNode && current != targetNode)
                gridManager.GetTileController(current.Position).SetColor(Color.yellow);

            yield return new WaitForSeconds(0.03f);

            foreach (Node neighbor in gridManager.GetNeighbors(current)) {
                if (!neighbor.IsWalkable || visited.Contains(neighbor)) continue;

                float newCost = current.actualCost + neighbor.terrainCost;

                if (newCost < neighbor.actualCost) {
                    neighbor.actualCost = newCost;
                    neighbor.cameFrom = current;

                    if (openSet.Contains(neighbor)) {
                        openSet.UpdatePriority(neighbor, newCost);
                    } else {
                        openSet.Enqueue(neighbor, newCost);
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

    private IEnumerator HighlightPathRoutine(Node endNode) {
        Node current = endNode.cameFrom;

        while (current != null && current != gridManager.startNode) {
            gridManager.GetTileController(current.Position).SetColor(Color.cyan);
            yield return new WaitForSeconds(0.05f);
            current = current.cameFrom;
        }
    }
}
