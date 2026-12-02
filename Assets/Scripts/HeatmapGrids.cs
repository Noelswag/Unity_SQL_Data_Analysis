using UnityEngine;
using System.Collections.Generic;


public class HeatmapGrids : MonoBehaviour

{
    [Header("Heatmap Settings")]
    [Range(0.5f, 5f)]
    public float gridSize = 1f;
    public int saturationThreshold = 50;
    public Color lowTrafficColor = Color.green;
    public Color highTrafficColor = Color.red;
    [Range(0, 1)]
    public float transparency = 0.5f;

    // This simulates the data list. You will eventually fill this from PHP.
    public List<Vector3> loadedDataPoints = new List<Vector3>();

    private Dictionary<Vector3Int, int> gridCounts = new Dictionary<Vector3Int, int>();
    private int maxCount = 0;

    [ContextMenu("Generate Heatmap")]
    public void ProcessData()
    {
        gridCounts.Clear();
        maxCount = 0;

        foreach (Vector3 pos in loadedDataPoints)
        {
            // Snap position to grid
            Vector3Int gridCoord = new Vector3Int(
                Mathf.RoundToInt(pos.x / gridSize),
                Mathf.RoundToInt(pos.y / gridSize),
                Mathf.RoundToInt(pos.z / gridSize)
            );

            if (gridCounts.ContainsKey(gridCoord))
                gridCounts[gridCoord]++;
            else
                gridCounts[gridCoord] = 1;

            if (gridCounts[gridCoord] > maxCount)
                maxCount = gridCounts[gridCoord];
        }
        Debug.Log("Heatmap generated with " + gridCounts.Count + " cells.");
    }

    void OnDrawGizmos()
    {
        if (gridCounts == null || gridCounts.Count == 0) return;

        foreach (var cell in gridCounts)
        {
            Vector3 drawPos = new Vector3(
                cell.Key.x * gridSize,
                cell.Key.y * gridSize,
                cell.Key.z * gridSize
            );

            // CHANGED: Use the manual threshold instead of the calculated maxCount
            // Clamp01 ensures it doesn't go above 1 (which would break the color)
            float intensity = Mathf.Clamp01((float)cell.Value / saturationThreshold);

            Color c = Color.Lerp(lowTrafficColor, highTrafficColor, intensity);
            c.a = transparency;
            Gizmos.color = c;

            Gizmos.DrawCube(drawPos, Vector3.one * gridSize);
        }
    }
}