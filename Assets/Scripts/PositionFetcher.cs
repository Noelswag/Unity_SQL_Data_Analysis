using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

[ExecuteAlways]
public class PositionFetcher : MonoBehaviour
{
    [Header("Server Config")]
    public string dataUrl = "https://your-server-url.com/get_positions.php";
    public string userUrl = "https://your-server-url.com/get_users.php";
    public string metaUrl = "https://your-server-url.com/get_session_meta.php";
    [Header("Heatmap References")]
    public HeatmapGrids heatmapScript;

    // --- USER LIST VARIABLES (Restored) ---
    [HideInInspector] public string[] userDisplayNames = new string[0];
    [HideInInspector] public List<UserOption> availableUsers = new List<UserOption>();
    [HideInInspector] public int currentUserIDFilter = 0; // 0 = All Users
    [HideInInspector] public int maxSessionIDFound = 100;

    // =========================================================
    // PART 1: HEATMAP & USER LIST LOGIC (Restored)
    // =========================================================

    public async void FetchUserList()
    {
        Debug.Log("Fetching User List...");
        using (UnityWebRequest www = UnityWebRequest.Get(userUrl))
        {
            var op = www.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (www.result == UnityWebRequest.Result.Success)
            {
                ProcessUserList(www.downloadHandler.text);
            }
            else
            {
                Debug.LogError("User Fetch Error: " + www.error);
            }
        }
    }

    private void ProcessUserList(string json)
    {
        availableUsers.Clear();
        // Add "All Users" default option
        availableUsers.Add(new UserOption { user_id = 0, first_name = "ALL", last_name = "USERS" });

        string wrappedJson = "{\"users\":" + json + "}";
        try
        {
            UserListWrapper wrapper = JsonUtility.FromJson<UserListWrapper>(wrappedJson);
            if (wrapper != null && wrapper.users != null)
            {
                availableUsers.AddRange(wrapper.users);
            }

            // Create the string array for the Inspector Dropdown
            userDisplayNames = availableUsers.Select(u =>
                u.user_id == 0 ? "All Users" : $"{u.first_name} {u.last_name} (ID: {u.user_id})"
            ).ToArray();

            Debug.Log($"User list updated. Found {availableUsers.Count} options.");
        }
        catch { Debug.LogWarning("Failed to parse User List."); }
    }

    // This matches the method name your Editor is looking for
    public async void DownloadData()
    {
        string url = dataUrl;
        if (currentUserIDFilter != 0) url += "?UID=" + currentUserIDFilter;

        Debug.Log($"Downloading Heatmap Data (Filter: {currentUserIDFilter})...");

        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            var op = www.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (www.result == UnityWebRequest.Result.Success)
            {
                List<Vector3> points = ParsePoints(www.downloadHandler.text);

                if (heatmapScript != null)
                {
                    heatmapScript.loadedDataPoints = points;
                    Debug.Log($"<color=green>Heatmap Data Loaded:</color> {points.Count} points.");
                }
            }
            else Debug.LogError("Download failed: " + www.error);
        }
    }

    // =========================================================
    // PART 2: PATH VISUALIZATION LOGIC (New)
    // =========================================================

    public async Task<List<Vector3>> FetchSessionPath(int sessionID)
    {
        string url = $"{dataUrl}?SID={sessionID}";
        // No UID filter here, because SID is specific enough

        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            var op = www.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (www.result != UnityWebRequest.Result.Success) return new List<Vector3>();

            return ParsePoints(www.downloadHandler.text);
        }
    }
    public async Task<string> FetchSessionMetadata(int sessionID)
    {
        string url = $"{metaUrl}?SID={sessionID}";

        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            var op = www.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (www.result == UnityWebRequest.Result.Success)
            {
                // Parse the combined JSON
                SessionMeta meta = JsonUtility.FromJson<SessionMeta>(www.downloadHandler.text);

                // 1. Update the Global Max ID automatically
                if (meta.max_session_id > 0)
                    maxSessionIDFound = meta.max_session_id;

                // 2. Return the name
                return meta.owner;
            }
            return "Error Connecting";
        }
    }

    // =========================================================
    // PART 3: SHARED HELPERS
    // =========================================================

    private List<Vector3> ParsePoints(string json)
    {
        List<Vector3> result = new List<Vector3>();
        string wrappedJson = "{\"items\":" + json + "}";
        try
        {
            PositionList data = JsonUtility.FromJson<PositionList>(wrappedJson);
            foreach (var item in data.items)
            {
                result.Add(new Vector3(item.x, item.y, item.z));
            }
        }
        catch { }
        return result;
    }

    // --- CLASSES ---
    [System.Serializable]
    public class UserOption
    {
        public int user_id;
        public string first_name; // Matches your DB
        public string last_name;  // Matches your DB
    }

    [System.Serializable]
    class SessionMeta
    {
        public int session_id;
        public string owner;
        public int max_session_id;
    }

    [System.Serializable] class UserListWrapper { public UserOption[] users; }
    [System.Serializable] class PositionEntry { public float x, y, z; }
    [System.Serializable] class PositionList { public PositionEntry[] items; }
}