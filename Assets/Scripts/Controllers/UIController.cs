using System;
using UnityEngine;

public class UIController : MonoBehaviour
{
    public static UIController Instance { get; private set; }
    public GridManager gridManager;

    public event EventHandler OnModeChanged;

    void Awake()
    {
        Instance = this;
    }

    public void SetStartMode()
    {
        gridManager.currentplacementMode = GridManager.PlacementMode.Start;
        OnModeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetTargetMode()
    {
        gridManager.currentplacementMode = GridManager.PlacementMode.Target;
        OnModeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetObstacleMode()
    {
        gridManager.currentplacementMode = GridManager.PlacementMode.Obstacle;
        OnModeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetRoadMode()
    {
        gridManager.currentplacementMode = GridManager.PlacementMode.Road;
        OnModeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetMudMode()
    {
        gridManager.currentplacementMode = GridManager.PlacementMode.Mud;
        OnModeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetHillMode()
    {
        gridManager.currentplacementMode = GridManager.PlacementMode.Hill;
        OnModeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetNoneMode()
    {
        gridManager.currentplacementMode = GridManager.PlacementMode.None;
        OnModeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void OnClearALL()
    { 
        GridManager.Instance.ResetGrid();
    }
}
