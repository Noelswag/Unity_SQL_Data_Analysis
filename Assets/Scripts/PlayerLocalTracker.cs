using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerLocalTracker : MonoBehaviour
{
    // If you still want to keep local heatmap, assign it; otherwise leave null.
    public HeatmapGrids heatmapScript;

    // Records every 0.5 seconds by default
    public float trackInterval = 0.5f;

    // Server endpoint that will receive position posts
    private const string BaseUrl = "https://your-server-url.com/";

    private string endpointUrl = BaseUrl + "position.php";

    private string deathEndpointUrl = BaseUrl + "death.php";

    private string pickupEndpointUrl = BaseUrl + "pickup.php";

    private string VictoryEndpointUrl = BaseUrl + "victory.php";

    private string enemyDeathEndpointUrl = BaseUrl + "enemy_death.php";

    private int attemptCount = 0;

    private bool won = false;


    [SerializeField]
    private SessionManager sessionManager;

    // Toggle to switch between local heatmap vs sending to server
    public bool sendToServer = false;

    private Coroutine sendCoroutine;

    // Cooldown to prevent duplicate death events (configurable in inspector)
    [SerializeField]
    [Tooltip("Minimum seconds between recorded death events to avoid duplicates.")]
    private float deathCooldownSeconds = 1.0f;

    // Tracks last time a death was recorded using realtime to avoid Time.time scaling issues
    private float lastDeathRecordTime = -Mathf.Infinity;

    void OnEnable()
    {
        sendCoroutine = StartCoroutine(SendPositionLoop());
    }

    void OnDisable()
    {
        if (sendCoroutine != null)
        {
            StopCoroutine(sendCoroutine);
            sendCoroutine = null;
        }
    }

    // Keep a simple coroutine-based loop; no Unity version checks required.
    private IEnumerator SendPositionLoop()
    {
        var wait = new WaitForSecondsRealtime(trackInterval);

        while (true)
        {
            Vector3 pos = transform.position;

            if (!sendToServer)
            {
                if (heatmapScript != null)
                    heatmapScript.loadedDataPoints.Add(pos);
            }
            else if (!string.IsNullOrEmpty(endpointUrl))
            {
                WWWForm form = new WWWForm();
                form.AddField("x", pos.x.ToString(CultureInfo.InvariantCulture));
                form.AddField("y", pos.y.ToString(CultureInfo.InvariantCulture));
                form.AddField("z", pos.z.ToString(CultureInfo.InvariantCulture));
                form.AddField("date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                if (sessionManager.GetCurrentSessionId() != 0) form.AddField("SID", sessionManager.GetCurrentSessionId().ToString());

                using (UnityWebRequest www = UnityWebRequest.Post(endpointUrl, form))
                {
                    yield return www.SendWebRequest();
                    if (www.result != UnityWebRequest.Result.Success)
                    {
                        Debug.LogWarning($"Position send failed: {www.error}");
                    }
                    else
                    {
                         Debug.Log("Position sent: " + www.downloadHandler.text);
                    }
                }
            }

            yield return wait;
        }
    }

    private IEnumerator SendDeathEvent(Vector3 pos)
    {
        // Increment attempts (starts at 1)
        attemptCount++;

        WWWForm form = new WWWForm();
        form.AddField("x", pos.x.ToString(CultureInfo.InvariantCulture));
        form.AddField("y", pos.y.ToString(CultureInfo.InvariantCulture));
        form.AddField("z", pos.z.ToString(CultureInfo.InvariantCulture));
        form.AddField("date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        form.AddField("attempt", attemptCount.ToString()); // Send the attempt number

        if (sessionManager != null && sessionManager.GetCurrentSessionId() != 0)
        {
            form.AddField("SID", sessionManager.GetCurrentSessionId().ToString());
        }

        using (UnityWebRequest www = UnityWebRequest.Post(deathEndpointUrl, form))
        {
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"Death event send failed: {www.error}");
            }
            else
            {
                Debug.Log($"Death recorded (Attempt {attemptCount}): " + www.downloadHandler.text);
            }
        }
    }

    public void RecordDeath()
    {
        Vector3 pos = transform.position;

        // Use realtime since startup to avoid issues if Time.timeScale changes (e.g. pause)
        if (Time.realtimeSinceStartup - lastDeathRecordTime < deathCooldownSeconds)
        {
            Debug.Log($"Death event suppressed - cooldown ({deathCooldownSeconds}s) active.");
            return;
        }

        lastDeathRecordTime = Time.realtimeSinceStartup;
        StartCoroutine(SendDeathEvent(pos));
    }

    private IEnumerator SendPickupEvent(string pickup, Vector3 pos)
    {
        WWWForm form = new WWWForm();
        form.AddField("x", pos.x.ToString(CultureInfo.InvariantCulture));
        form.AddField("y", pos.y.ToString(CultureInfo.InvariantCulture));
        form.AddField("z", pos.z.ToString(CultureInfo.InvariantCulture));
        form.AddField("date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        form.AddField("type", pickup);

        if (sessionManager != null && sessionManager.GetCurrentSessionId() != 0)
        {
            form.AddField("SID", sessionManager.GetCurrentSessionId().ToString());
        }

        using (UnityWebRequest www = UnityWebRequest.Post(pickupEndpointUrl, form))
        {
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"Pickup upload failed: {www.error}");
            }
            else
            {
                Debug.Log($"Pickup recorded: " + www.downloadHandler.text);
            }
        }
    }

    public void RecordPickup(string pickup)
    {
        Vector3 pos = transform.position;
        StartCoroutine(SendPickupEvent(pickup, pos));
    }


    private IEnumerator SendVictory()
    {
        WWWForm form = new WWWForm();

        form.AddField("date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        form.AddField("attempt", (attemptCount + 1 ).ToString());
        if (sessionManager != null && sessionManager.GetCurrentSessionId() != 0)
        {
            form.AddField("SID", sessionManager.GetCurrentSessionId().ToString());
        }

        using (UnityWebRequest www = UnityWebRequest.Post(VictoryEndpointUrl, form))
        {
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"Victory upload failed: {www.error}");
            }
            else
            {
                Debug.Log($"Victory recorded: " + www.downloadHandler.text);
            }
        }
    }

    public void RecordVictory()
    {
        if (won) return; // Prevent multiple victory records
        won = true;
        StartCoroutine(SendVictory());
    }

    private IEnumerator SendEnemyDeath(string type, Vector3 pos)
    {
        WWWForm form = new WWWForm();
        form.AddField("x", pos.x.ToString(CultureInfo.InvariantCulture));
        form.AddField("y", pos.y.ToString(CultureInfo.InvariantCulture));
        form.AddField("z", pos.z.ToString(CultureInfo.InvariantCulture));
        form.AddField("date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        form.AddField("type", type);

        if (sessionManager != null && sessionManager.GetCurrentSessionId() != 0)
        {
            form.AddField("SID", sessionManager.GetCurrentSessionId().ToString());
        }

        using (UnityWebRequest www = UnityWebRequest.Post(enemyDeathEndpointUrl, form))
        {
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"enemydeath upload failed: {www.error}");
            }
            else
            {
                Debug.Log($"enemydeath recorded: " + www.downloadHandler.text);
            }
        }
    }

    public void RecordEnemyDeath(GameObject enemy)
    {
        Vector3 pos = enemy.transform.position;
        string type = enemy.name;
        StartCoroutine(SendEnemyDeath(type, pos));
    }
}