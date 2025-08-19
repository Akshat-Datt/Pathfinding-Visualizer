using UnityEngine;

public class MouseHandler : MonoBehaviour
{
    public static MouseHandler Instance { get; private set; }
    public Camera cam;
    public GridManager gridManager;

    void Awake()
    {
        Instance = this;
    }

    public Vector2Int NodePosition()
    {
        Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int gridPos = Vector2Int.RoundToInt(mousePos);
        return gridPos;
    }
}
