using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }
    public int width = 20;
    public int height = 12;
    public Node startNode;
    public Node targetNode;
    public GameObject tilePrefab;
    private BFSPathfinder bfs;
    private DijkstraPathfinder dijkstra;
    private AStarPathfinder aStar;

    public Node[,] grid;

    TileCollider[,] tileGrid;

    public enum PlacementMode
    {
        None,
        Start,
        Target,
        Obstacle,
        Road,
        Mud,
        Hill
    }

    public PlacementMode currentplacementMode = PlacementMode.None;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        GenerateGrid();
        bfs = new BFSPathfinder(this);
        dijkstra = new DijkstraPathfinder(this);
        aStar = new AStarPathfinder(this);
    }

    void GenerateGrid()
    {
        grid = new Node[width, height];

        tileGrid = new TileCollider[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                grid[x, y] = new Node(pos);

                GameObject tile = Instantiate(tilePrefab, (Vector2)pos, Quaternion.identity, transform);
                TileCollider tileCollider = tile.GetComponentInChildren<TileCollider>();
                tileCollider.node = GetNode(pos);
                tile.name = $"Tile_{x}_{y}";

                tileGrid[x, y] = tileCollider;
            }
        }
    }

    public Node GetNode(Vector2Int position)
    {
        return grid[position.x, position.y];
    }

    public TileCollider GetTileController(Vector2Int position)
    {
        return tileGrid[position.x, position.y];
    }

    public List<Node> GetNeighbors(Node current)
    {
        List<Node> neighbors = new List<Node>();
        Vector2Int[] directions = {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

        foreach (var dir in directions)
        {
            Vector2Int neighborPos = current.Position + dir;
            if (IsInBounds(neighborPos))
            {
                Node neighbor = grid[neighborPos.x, neighborPos.y];
                neighbors.Add(neighbor);
            }
        }

        return neighbors;
    }
    bool IsInBounds(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < grid.GetLength(0) &&
               pos.y >= 0 && pos.y < grid.GetLength(1);
    }

    public void ResetGrid()
    {
        for (int x = 0; x < grid.GetLength(0); x++)
        {
            for (int y = 0; y < grid.GetLength(1); y++)
            {
                Node node = grid[x, y];
                TileCollider tile = tileGrid[x, y];

                // Reset everything
                node.SetType(NodeType.Empty);
                node.cameFrom = null;
                node.actualCost = float.MaxValue;
                node.estimatedCost = 0;

                tile.UpdateVisual();
            }
        }

        // Clear references
        startNode = null;
        targetNode = null;
    }


    public void RunBFS()
    {
        if (startNode == null || targetNode == null)
        {
            Debug.Log("Both Start and Target nodes must be set before running BFS.");
            return;
        }
        bfs.StartBFS(startNode, targetNode, this);
    }

    public void RunDijkstra()
    {
        if (startNode == null || targetNode == null)
        {
            Debug.LogWarning("Start/Target not set.");
            return;
        }

        dijkstra.StartDijkstra(startNode, targetNode, this);
    }

    public void RunAStar()
    {
        if (startNode == null || targetNode == null)
        {
            Debug.LogWarning("Start/Target not set.");
            return;
        }

        aStar.StartAStar(startNode, targetNode, this);
    }
}
