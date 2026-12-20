using UnityEngine;
using TMPro;

public class RehabTracker : MonoBehaviour
{
    [Header("References")]
    [Tooltip("CenterEyeAnchor from OVRCameraRig")]
    public Transform userHead;
    [Tooltip("World-space UI text to display tracking data in VR")]
    public TMP_Text vrDebugText;

    [Header("Settings Physiotherapist")]
    [Tooltip("How many centimeters the patient must lower to count as a squat/flexion")]
    public float flexionThresholdCm = 15f;

    [Header("Real-Time Data (Read Only)")]
    public float baseHeightMeters = 1.65f;
    public float currentDropCm;
    public bool isFlexing;

    public bool autoCalibrateOnStart = false;

    void OnEnable()
    {
        if (PhysioSettingsStore.Instance != null) PhysioSettingsStore.Instance.Changed += ApplySettings;
    }

    void OnDisable()
    {
        if (PhysioSettingsStore.Instance != null) PhysioSettingsStore.Instance.Changed -= ApplySettings;
    }

    void Start()
    {
        if (PhysioSettingsStore.Instance != null) ApplySettings(PhysioSettingsStore.Instance.Current);

        if (autoCalibrateOnStart) Invoke(nameof(CalibrateBaseHeight), 0.5f);
    }

    void Update()
    {
        if (userHead == null) return;

        // Quick key to recalibrate from PC / Simulator
        if (Input.GetKeyDown(KeyCode.C))
        {
            CalibrateBaseHeight();
        }

        // Calculate height drop relative to the calibrated base height (in cm)
        currentDropCm = (baseHeightMeters - userHead.position.y) * 100f;
        isFlexing = currentDropCm >= flexionThresholdCm;

        if (vrDebugText != null)
        {
            string status = isFlexing ? "<color=green>FLEXION OK</color>" : "STANDING / BASE";
            vrDebugText.text = $"Base Height: {baseHeightMeters:F2} m\n" +
                               $"Current Height: {userHead.position.y:F2} m\n" +
                               $"Drop: {currentDropCm:F1} cm (Target: {flexionThresholdCm} cm)\n" +
                               $"Status: {status}";
        }
    }

    void ApplySettings(PhysioSettings settings)
    {
        flexionThresholdCm = settings.flexionThresholdCm;
    }

    // Public method to be called from a UI button or session start
    public void CalibrateBaseHeight()
    {
        if (userHead == null) return;
        baseHeightMeters = userHead.position.y;
        GardenEvents.RaiseCalibrationCompleted();
    }
}