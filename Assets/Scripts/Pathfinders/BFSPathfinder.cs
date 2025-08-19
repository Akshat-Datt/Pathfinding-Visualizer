using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BFSPathfinder
{
    private GridManager gridManager;

    public BFSPathfinder(GridManager gridManager)
    {
        this.gridManager = gridManager;
    }

    public void StartBFS(Node startNode, Node targetNode, GridManager host)
    {
        host.StartCoroutine(FindPathRoutine(startNode, targetNode));
    }
    private IEnumerator FindPathRoutine(Node startNode, Node targetNode)
    {
        Queue<Node> queue = new Queue<Node>();
        HashSet<Node> visited = new HashSet<Node>();

        foreach (Node node in gridManager.grid)
        {
            node.cameFrom = null;
        }

        queue.Enqueue(startNode);
        visited.Add(startNode);

        bool pathFound = false;

        while (queue.Count > 0)
        {
            Node current = queue.Dequeue();

            if (current != startNode && current != targetNode)
            {
                gridManager.GetTileController(current.Position).SetColor(Color.yellow);
                yield return new WaitForSeconds(0.03f);
            }

            if (current == targetNode)
            {
                pathFound = true;
                break;
            }

            foreach (Node neighbor in gridManager.GetNeighbors(current))
            {
                if (!visited.Contains(neighbor) && neighbor.IsWalkable)
                {
                    neighbor.cameFrom = current;
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }

        if (pathFound)
        {
            yield return HighlightPathRoutine(targetNode);
        }
        else
        {
            Debug.Log("No path found!");
        }
    }


    private IEnumerator HighlightPathRoutine(Node endNode)
    {
        Node current = endNode.cameFrom;

        while (current != null && current != gridManager.startNode)
        {
            gridManager.GetTileController(current.Position).SetColor(Color.cyan);
            yield return new WaitForSeconds(0.05f);
            current = current.cameFrom;
        }
    }


}
