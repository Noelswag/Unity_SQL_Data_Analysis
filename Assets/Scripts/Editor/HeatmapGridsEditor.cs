using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(HeatmapGrids))]
public class HeatmapGridsEditor : Editor
{
    private int selectedUserIndex = 0;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        HeatmapGrids myScript = (HeatmapGrids)target;
        PositionFetcher fetcher = myScript.GetComponent<PositionFetcher>();
        if (fetcher == null) fetcher = FindFirstObjectByType<PositionFetcher>();

        GUILayout.Space(20);
        GUILayout.Label("--- DATABASE FILTERS ---", EditorStyles.boldLabel);

        if (fetcher != null)
        {
            // 1. UPDATE BUTTON
            if (GUILayout.Button("Update User List"))
            {
                fetcher.FetchUserList();
            }

            GUILayout.Space(5);

            // 2. DROPDOWN
            if (fetcher.userDisplayNames != null && fetcher.userDisplayNames.Length > 0)
            {
                selectedUserIndex = EditorGUILayout.Popup("Select User", selectedUserIndex, fetcher.userDisplayNames);

                // Safe check to prevent index errors
                if (selectedUserIndex < fetcher.availableUsers.Count)
                {
                    int realID = fetcher.availableUsers[selectedUserIndex].user_id; // Using correct 'user_id'
                    fetcher.currentUserIDFilter = realID;
                }
            }
            else
            {
                GUILayout.Label("List empty. Click 'Update User List'.", EditorStyles.miniLabel);
            }
        }

        GUILayout.Space(10);
        GUILayout.Label("--- OPERATIONS ---", EditorStyles.boldLabel);

        // 3. DOWNLOAD BUTTON
        string btnLabel = (fetcher != null && fetcher.currentUserIDFilter != 0)
            ? $"Download (User ID: {fetcher.currentUserIDFilter})"
            : "Download (All Users)";

        if (GUILayout.Button(btnLabel, GUILayout.Height(30)))
        {
            if (fetcher != null) fetcher.DownloadData();
        }

        // 4. GENERATE BUTTON
        GUI.enabled = (myScript.loadedDataPoints != null && myScript.loadedDataPoints.Count > 0);
        if (GUILayout.Button("Generate Heatmap", GUILayout.Height(30)))
        {
            myScript.ProcessData();
            SceneView.RepaintAll();
        }
        GUI.enabled = true;

        // 5. CLEAR BUTTON
        if (GUILayout.Button("Clear All Data"))
        {
            myScript.loadedDataPoints.Clear();
            myScript.ProcessData();
            SceneView.RepaintAll();
        }
    }
}