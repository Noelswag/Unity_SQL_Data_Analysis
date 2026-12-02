using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using System.Collections.Generic;

[ExecuteAlways]
public class EventFetcher : MonoBehaviour
{
    [Header("Server Config")]
    public string baseUrl = "https://your-server-url.com/";

    public Dictionary<string, List<GameEvent>> cachedEvents = new Dictionary<string, List<GameEvent>>();

    // --- 1. FETCH MAX SESSION ---
    // connect to your existing get_session_meta.php
    public async Task<int> FetchMaxSessionID()
    {
        string url = $"{baseUrl}get_session_meta.php";
        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            var op = www.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (www.result == UnityWebRequest.Result.Success)
            {
                // Parse {"max_session_id": 48, ...}
                // We use a simple wrapper to avoid complex parsing
                string json = www.downloadHandler.text;
                try
                {
                    MetaWrapper meta = JsonUtility.FromJson<MetaWrapper>(json);
                    return meta.max_session_id;
                }
                catch
                {
                    Debug.LogWarning("Could not parse Session Meta: " + json);
                }
            }
        }
        return 10; // Fallback
    }

    // --- 2. DOWNLOAD EVENTS (Parallel) ---
    public async Task DownloadAllEvents(bool useSession, int id)
    {
        cachedEvents.Clear();
        string mode = useSession ? "SID" : "UID";

        var taskDeaths = FetchRaw("get_deaths.php", mode, id);
        var taskPickups = FetchRaw("get_pickups.php", mode, id);
        var taskKills = FetchRaw("get_kills.php", mode, id);
        var taskWins = FetchRaw("get_wins.php", mode, id);

        await Task.WhenAll(taskDeaths, taskPickups, taskKills, taskWins);

        cachedEvents["Death"] = taskDeaths.Result;
        cachedEvents["Pickup"] = taskPickups.Result;
        cachedEvents["Kill"] = taskKills.Result;
        cachedEvents["Win"] = taskWins.Result;

        Debug.Log("Events Downloaded & Cached.");
    }

    private async Task<List<GameEvent>> FetchRaw(string scriptName, string mode, int id)
    {
        string url = $"{baseUrl}{scriptName}?mode={mode}&id={id}";
        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            var op = www.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (www.result == UnityWebRequest.Result.Success)
            {
                try { return JsonUtility.FromJson<EventWrapper>(www.downloadHandler.text).items; }
                catch { return new List<GameEvent>(); }
            }
            return new List<GameEvent>();
        }
    }

    // --- DATA CLASSES ---
    [System.Serializable] public class GameEvent { public float x, y, z; public string sub_type; }
    [System.Serializable] class EventWrapper { public List<GameEvent> items; }
    [System.Serializable] class MetaWrapper { public int max_session_id; } // Matches your PHP JSON key
}