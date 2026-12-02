using UnityEngine;
using System.Collections.Generic;

[ExecuteAlways]
public class PathVisualizer : MonoBehaviour
{
    [Header("References")]
    public PositionFetcher fetcher; // Link this in Inspector!

    [Header("Visual Settings")]
    public Color pathColor = Color.cyan;
    public bool showWaypoints = true;
    public float pointSize = 0.2f;

    [Header("Session Data")]
    public int sessionID = 1;
    public string sessionOwner = "None";

    // STORAGE
    [HideInInspector] public List<Vector3> downloadedPoints = new List<Vector3>();
    public List<Vector3> displayPoints = new List<Vector3>();


    // --- 1. DOWNLOAD (Asks Fetcher) ---
    public async void DownloadSession()
    {
        if (fetcher == null) fetcher = GetComponent<PositionFetcher>();
        if (fetcher == null) { Debug.LogError("No PositionFetcher found!"); return; }

        Debug.Log("Requesting data from PositionFetcher...");

        // 1. Get Name
        sessionOwner = await fetcher.FetchSessionMetadata(sessionID);

        // 2. Get Points
        downloadedPoints = await fetcher.FetchSessionPath(sessionID);

        Debug.Log($"<color=cyan>Download Finished.</color> Got {downloadedPoints.Count} points for {sessionOwner}.");
    }

    // --- 2. GENERATE (Visuals) ---
    public void GeneratePath()
    {
        if (downloadedPoints.Count == 0)
        {
            Debug.LogWarning("No data in memory. Click Download first.");
            return;
        }
        displayPoints = new List<Vector3>(downloadedPoints);
    }

    // --- 3. CLEAR ---
    public void ClearPath()
    {
        displayPoints.Clear();
        // Optional: Clear memory too if you want strict separation
        // downloadedPoints.Clear(); 
        sessionOwner = "None";
    }

    // --- GIZMOS ---
    void OnDrawGizmos()
    {
        if (displayPoints == null || displayPoints.Count < 2) return;

        Gizmos.color = pathColor;
        for (int i = 0; i < displayPoints.Count - 1; i++)
        {
            Gizmos.DrawLine(displayPoints[i], displayPoints[i + 1]);
        }

        if (showWaypoints)
        {
            Gizmos.color = new Color(pathColor.r, pathColor.g, pathColor.b, 0.5f);
            foreach (var p in displayPoints) Gizmos.DrawSphere(p, pointSize);

            Gizmos.color = Color.green; Gizmos.DrawWireSphere(displayPoints[0], pointSize * 2);
            Gizmos.color = Color.red; Gizmos.DrawWireSphere(displayPoints[displayPoints.Count - 1], pointSize * 2);
        }
    }
}