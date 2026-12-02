using UnityEngine;
using System.Collections.Generic;

[ExecuteAlways]
public class EventVisualizer : MonoBehaviour
{
    // --- ENUM (Reconstructed from your Prefab) ---
    public enum SimUser
    {
        ALL_USERS = 0,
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

    [Header("References")]
    public EventFetcher fetcher;

    [Header("Icon Settings")]
    public float iconSize = 1.0f;
    public bool faceCamera = true;

    // --- DATA STATE (Managed by Editor Script) ---
    [HideInInspector] public bool useSessionID = true;
    [HideInInspector] public int sessionID = 1;
    [HideInInspector] public int maxSessionFound = 10; // Dynamic Max
    [HideInInspector] public SimUser selectedUser = SimUser.User_01;

    // --- CONFIG ---
    [System.Serializable]
    public struct VisualConfig
    {
        public string label;
        public string category;
        public string subType;
        public Sprite icon;
        public Color tint;
    }
    public List<VisualConfig> spriteConfigs;

    private GameObject container;

    // --- MAIN LOGIC ---

    public async void DownloadData()
    {
        if (!fetcher) fetcher = GetComponent<EventFetcher>();

        // 1. UPDATE MAX SESSION
        int newMax = await fetcher.FetchMaxSessionID();
        if (newMax > 0) maxSessionFound = newMax;

        // 2. DOWNLOAD EVENTS
        int id = useSessionID ? sessionID : (int)selectedUser;
        Debug.Log($"[EventVisualizer] Downloading for {(useSessionID ? "Session " + id : selectedUser.ToString())} (Max Session: {maxSessionFound})...");

        await fetcher.DownloadAllEvents(useSessionID, id);
        RefreshVisuals(null);
    }

    public void RefreshVisuals(Dictionary<string, bool> activeToggles)
    {
        if (container) DestroyImmediate(container);
        var old = transform.Find("Event_Icons");
        if (old) DestroyImmediate(old.gameObject);

        container = new GameObject("Event_Icons");
        container.transform.parent = transform;
        container.transform.localPosition = Vector3.zero;
        container.transform.localRotation = Quaternion.identity;

        if (fetcher != null && fetcher.cachedEvents.Count > 0)
        {
            foreach (var config in spriteConfigs)
            {
                if (activeToggles != null && activeToggles.ContainsKey(config.label) && !activeToggles[config.label]) continue;

                if (fetcher.cachedEvents.TryGetValue(config.category, out var events))
                {
                    foreach (var ev in events)
                    {
                        if (!string.IsNullOrEmpty(config.subType) && ev.sub_type != config.subType) continue;
                        SpawnIcon(ev, config);
                    }
                }
            }
        }
    }

    void SpawnIcon(EventFetcher.GameEvent ev, VisualConfig config)
    {
        GameObject obj = new GameObject(config.label);

        // OFFSET: Y + 5
        obj.transform.position = new Vector3(ev.x, ev.y + 5.0f, ev.z);

        // ROTATION: 90 degrees on Y
        obj.transform.rotation = Quaternion.Euler(0, 90, 0);

        obj.transform.parent = container.transform;
        obj.transform.localScale = Vector3.one * iconSize;

        // Add Billboard component if needed
        if (faceCamera) obj.AddComponent<BillboardEffect>();

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = config.icon;
        sr.color = config.tint;
    }
}

// --- THIS WAS MISSING IN PREVIOUS VERSION ---
public class BillboardEffect : MonoBehaviour
{
    void OnRenderObject()
    {
        Camera cam = Camera.current;
        if (!cam) return;

        // Make the object look at the camera
        transform.LookAt(transform.position + cam.transform.rotation * Vector3.forward,
                         cam.transform.rotation * Vector3.up);
    }
}