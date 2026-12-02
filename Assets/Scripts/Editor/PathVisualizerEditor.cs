using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(PathVisualizer))]
public class PathVisualizerEditor : Editor
{
    // We no longer need a const 'maxID' here, we read it from the script!

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        PathVisualizer script = (PathVisualizer)target;

        // Ensure fetcher is linked
        if (script.fetcher == null) script.fetcher = script.GetComponent<PositionFetcher>();

        GUILayout.Space(20);
        GUILayout.Label("--- SESSION CONTROLS ---", EditorStyles.boldLabel);

        // INFO BOX
        GUIStyle style = new GUIStyle(EditorStyles.helpBox) { fontSize = 12, alignment = TextAnchor.MiddleCenter };
        GUILayout.Label($"Session: {script.sessionID}\nOwner: {script.sessionOwner}\nBuffer: {script.downloadedPoints.Count} | Visible: {script.displayPoints.Count}", style);

        GUILayout.Space(10);

        // --- DYNAMIC SLIDER ---
        // 1. Get the max ID from the fetcher. If it's 0 (not loaded yet), default to 100.
        int currentMax = (script.fetcher != null && script.fetcher.maxSessionIDFound > 0)
                         ? script.fetcher.maxSessionIDFound : 100;

        // 2. Draw Slider
        script.sessionID = EditorGUILayout.IntSlider("Session ID", script.sessionID, 1, currentMax);

        GUILayout.Space(15);

        // BUTTONS
        if (GUILayout.Button("Download Session Data", GUILayout.Height(30)))
        {
            // This calls FetchSessionMetadata -> Which updates the Name AND the Max ID
            script.DownloadSession();
        }

        EditorGUI.BeginDisabledGroup(script.downloadedPoints.Count == 0);
        if (GUILayout.Button("Generate Visuals", GUILayout.Height(30)))
        {
            script.GeneratePath();
            SceneView.RepaintAll();
        }
        EditorGUI.EndDisabledGroup();

        if (GUILayout.Button("Clear Visuals", GUILayout.Height(25)))
        {
            script.ClearPath();
            SceneView.RepaintAll();
        }
    }
}