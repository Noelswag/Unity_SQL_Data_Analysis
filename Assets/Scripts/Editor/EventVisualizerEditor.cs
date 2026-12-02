using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(EventVisualizer))]
[CanEditMultipleObjects] // This stops the "Multi-object editing not supported" error
public class EventVisualizerEditor : Editor
{
    // We keep track of which checkboxes are open
    Dictionary<string, bool> toggles = new Dictionary<string, bool>();

    public override void OnInspectorGUI()
    {
        // 1. Get the target script
        EventVisualizer script = (EventVisualizer)target;

        // 2. Draw the standard stuff (Scripts reference, Sprite Configs, Icon Size, Face Camera)
        // We exclude the variables we want to draw manually
        DrawPropertiesExcluding(serializedObject, "m_Script", "useSessionID", "sessionID", "selectedUser", "maxSessionFound");
        serializedObject.ApplyModifiedProperties();

        GUILayout.Space(15);
        GUILayout.Label("--- DATA SELECTION ---", EditorStyles.boldLabel);

        // 3. SELECTION MODE (Session vs User)
        GUILayout.BeginHorizontal();
        if (GUILayout.Toggle(script.useSessionID, "By Session", EditorStyles.miniButtonLeft))
        {
            script.useSessionID = true;
        }
        if (GUILayout.Toggle(!script.useSessionID, "By User", EditorStyles.miniButtonRight))
        {
            script.useSessionID = false;
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(5);

        // 4. DYNAMIC INPUTS
        if (script.useSessionID)
        {
            // SLIDER: The max value comes from 'maxSessionFound', which updates after every download
            script.sessionID = EditorGUILayout.IntSlider("Session ID", script.sessionID, 1, script.maxSessionFound);

            // Helpful info box
            EditorGUILayout.HelpBox($"Max Session found on server: {script.maxSessionFound}", MessageType.Info);
        }
        else
        {
            // DROPDOWN: Uses the 'SimUser' Enum we defined in the main script
            script.selectedUser = (EventVisualizer.SimUser)EditorGUILayout.EnumPopup("Select User", script.selectedUser);
        }

        GUILayout.Space(10);

        // 5. DOWNLOAD BUTTON
        GUI.backgroundColor = Color.cyan;
        if (GUILayout.Button("DOWNLOAD DATA", GUILayout.Height(35)))
        {
            // This functions updates the max session AND downloads events
            script.DownloadData();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(20);
        GUILayout.Label("--- VISUAL FILTERS ---", EditorStyles.boldLabel);

        // 6. DYNAMIC CHECKBOXES (Generated from SpriteConfigs)
        bool changeDetected = false;
        if (script.spriteConfigs != null)
        {
            foreach (var config in script.spriteConfigs)
            {
                if (string.IsNullOrEmpty(config.label)) continue;

                // Initialize if missing
                if (!toggles.ContainsKey(config.label)) toggles[config.label] = true;

                // Draw Toggle
                bool oldVal = toggles[config.label];
                toggles[config.label] = EditorGUILayout.ToggleLeft($" Show {config.label}", oldVal);

                if (oldVal != toggles[config.label]) changeDetected = true;
            }
        }

        // 7. REFRESH BUTTONS
        if (changeDetected)
        {
            script.RefreshVisuals(toggles);
        }

        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Force Refresh Visuals"))
        {
            script.RefreshVisuals(toggles);
        }
        if (GUILayout.Button("Clear All"))
        {
            // Helper to clear icons manually
            var t = script.transform.Find("Event_Icons");
            if (t) DestroyImmediate(t.gameObject);
        }
        GUILayout.EndHorizontal();

        // 8. SAVE CHANGES
        if (GUI.changed) EditorUtility.SetDirty(script);
    }
}