using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using static UnityEngine.Rendering.GPUSort;
public class SessionManager : MonoBehaviour
{
    private const string BaseUrl = "https://your-server-url.com/";

    public enum SimUser
    {
        User_01 = 1,
        User_02 = 2,
        User_03 = 3,
        User_04 = 4,
        User_05 = 5,
        User_06 = 6,
        User_07 = 7,
        User_08 = 8,
        User_09 = 9,
        User_10 = 10,
        User_11 = 11,
        User_12 = 12
    }

    [SerializeField] private SimUser User = SimUser.User_01;

    private uint userId;
    private uint currentSessionId = 0;

    // Heartbeat settings
    [SerializeField] private float heartbeatInterval = 5f; // seconds; 1s is aggressive - consider larger value
    private Coroutine heartbeatCoroutine;
    private bool isQuitting = false;



    void Start()
    {
        userId = (uint)User; // Change user as needed
        StartCoroutine(UploadSessionStart(DateTime.Now, userId));
    }

    void Update()
    {
        // nothing here for quit handling
    }

    void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            // On mobile suspend, send a final blocking end if you want the session to end on pause
            if (currentSessionId != 0)
            {
                try
                {
                    SendSessionEndBlocking(DateTime.Now, currentSessionId);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("Blocking session end on pause failed: " + ex);
                }
            }
        }
    }

    // Called when the application is quitting (desktop, standalone)
    void OnApplicationQuit()
    {
        isQuitting = true;

        if (currentSessionId == 0) return;

        // Stop heartbeat to avoid racing with the final blocking send
        if (heartbeatCoroutine != null)
        {
            StopCoroutine(heartbeatCoroutine);
            heartbeatCoroutine = null;
        }

        // Final blocking send to increase chance server receives final end timestamp
        try
        {
            SendSessionEndBlocking(DateTime.Now, currentSessionId);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Blocking session end failed: " + ex);
        }
    }

    IEnumerator UploadSessionStart(DateTime time, uint userId)
    {
        WWWForm form = new WWWForm();
        form.AddField("date", time.ToString("yyyy-MM-dd HH:mm:ss"));
        form.AddField("UID", userId.ToString());
        UnityWebRequest www = UnityWebRequest.Post(BaseUrl + "sessionstart.php", form);
        yield return www.SendWebRequest();
        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
        }
        else
        {
            Debug.Log("Form upload complete!" + www.downloadHandler.text);
            var match = System.Text.RegularExpressions.Regex.Match(www.downloadHandler.text, @"SID:(\d+)");
            if (match.Success && uint.TryParse(match.Groups[1].Value, out uint sessionId))
            {
                currentSessionId = sessionId;
                // start heartbeat to keep the server end-time fresh (non-blocking)
                if (heartbeatCoroutine == null)
                    heartbeatCoroutine = StartCoroutine(SessionHeartbeat());
            }
            else
            {
                Debug.LogWarning("Could not extract SESSION ID");
            }
        }
    }

    // Non-blocking: periodically POST the current end-time (or heartbeat) while the session is active
    private IEnumerator SessionHeartbeat()
    {
        // Use a dedicated endpoint if available (e.g. sessionheartbeat.php). If not,
        // using sessionend.php repeatedly must be supported by your server (idempotent/update).
        string url = BaseUrl + "sessionend.php";

        while (!isQuitting && currentSessionId != 0)
        {
            WWWForm form = new WWWForm();
            form.AddField("date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            form.AddField("SID", currentSessionId.ToString());

            using (UnityWebRequest www = UnityWebRequest.Post(url, form))
            {
                yield return www.SendWebRequest();
                if (www.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning($"Heartbeat failed: {www.error}");
                    // Optionally implement retry/backoff logic here
                }
                else
                {
                    // success - optionally inspect www.downloadHandler.text
                }
            }

            yield return new WaitForSeconds(heartbeatInterval);
        }
    }

    // Synchronous POST to improve delivery reliability on quit. Use only if acceptable to block briefly.
    private void SendSessionEndBlocking(DateTime time, uint sessionId)
    {
        string url = BaseUrl + "sessionend.php";
        string postData = $"date={UnityWebRequest.EscapeURL(time.ToString("yyyy-MM-dd HH:mm:ss"))}&SID={sessionId}";
        byte[] data = Encoding.UTF8.GetBytes(postData);

        // Ensure TLS1.2 available where required
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

        var req = (HttpWebRequest)WebRequest.Create(url);
        req.Method = "POST";
        req.ContentType = "application/x-www-form-urlencoded";
        req.ContentLength = data.Length;
        req.Timeout = 5000; // milliseconds - avoid hanging too long

        try
        {
            using (var reqStream = req.GetRequestStream())
            {
                reqStream.Write(data, 0, data.Length);
            }

            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream()))
            {
                var respText = sr.ReadToEnd();
                Debug.Log("Blocking send response: " + respText);
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Blocking session end failed: " + ex);
        }
    }

    public uint GetCurrentSessionId()
    {
        return currentSessionId;
    }
}