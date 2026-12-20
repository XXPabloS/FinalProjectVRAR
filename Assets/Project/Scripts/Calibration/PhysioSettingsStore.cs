using System;
using System.IO;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PhysioSettingsStore : MonoBehaviour
{
    public static PhysioSettingsStore Instance { get; private set; }

    public PhysioSettings Current { get; private set; }
    public event Action<PhysioSettings> Changed;

    string FilePath => Path.Combine(Application.persistentDataPath, "physio.json");

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Load();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Load()
    {
        Current = new PhysioSettings();

        if (File.Exists(FilePath))
        {
            try { Current = JsonUtility.FromJson<PhysioSettings>(File.ReadAllText(FilePath)); }
            catch (Exception e) { Debug.LogWarning($"PhysioSettingsStore: could not read settings. {e.Message}", this); }
        }

        Changed?.Invoke(Current);
    }

    public void Save()
    {
        File.WriteAllText(FilePath, JsonUtility.ToJson(Current, true));
    }

    public void NotifyChanged() => Changed?.Invoke(Current);

    public void ResetToDefaults()
    {
        Current = new PhysioSettings();
        NotifyChanged();
    }
}