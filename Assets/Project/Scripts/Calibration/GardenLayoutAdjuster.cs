using System;
using UnityEngine;

public class GardenLayoutAdjuster : MonoBehaviour
{
    [Serializable]
    public class Placement
    {
        public Transform target;
        public GameObject prefab;          // se instancia si target está vacío
        public bool requiresFlexion = true;

        [NonSerialized] public Vector3 designLocalPos;
        [NonSerialized] public Quaternion designLocalRot;
    }

    [SerializeField] RehabTracker tracker;
    [SerializeField] Transform spawnRoot;
    [SerializeField] Placement[] placements;

    [Header("Design reference")]
    [SerializeField] Transform designOrigin;
    [SerializeField] float designEyeHeight = 1.65f;

    [Header("Flexion items")]
    [SerializeField] float restHandRatio = 0.45f;
    [SerializeField] float minHeight = 0.25f;

    Transform Origin => designOrigin != null ? designOrigin : transform;

    Vector3 origin;
    Quaternion facing = Quaternion.identity;
    bool calibrated;

    void Awake()
    {
        CaptureDesign();
    }

    void CaptureDesign()
    {
        Quaternion designFrame = Quaternion.Euler(0f, Origin.eulerAngles.y, 0f);
        Quaternion inverse = Quaternion.Inverse(designFrame);

        foreach (Placement p in placements)
        {
            if (p.target == null)
            {
                if (p.prefab == null) continue;
                p.target = Instantiate(p.prefab, spawnRoot).transform;
            }

            p.designLocalPos = inverse * (p.target.position - Origin.position);
            p.designLocalRot = inverse * p.target.rotation;
        }
    }

    void OnEnable()
    {
        GardenEvents.CalibrationCompleted += OnCalibrated;
        if (PhysioSettingsStore.Instance != null) PhysioSettingsStore.Instance.Changed += OnSettingsChanged;
    }

    void OnDisable()
    {
        GardenEvents.CalibrationCompleted -= OnCalibrated;
        if (PhysioSettingsStore.Instance != null) PhysioSettingsStore.Instance.Changed -= OnSettingsChanged;
    }

    void OnCalibrated()
    {
        Transform head = tracker.userHead;
        Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);

        facing = forward.sqrMagnitude > 0.01f ? Quaternion.LookRotation(forward) : Quaternion.identity;
        origin = new Vector3(head.position.x, 0f, head.position.z);
        calibrated = true;

        Apply();
    }

    void OnSettingsChanged(PhysioSettings settings)
    {
        if (calibrated) Apply();
    }

    void Apply()
    {
        PhysioSettings settings = PhysioSettingsStore.Instance != null
            ? PhysioSettingsStore.Instance.Current
            : new PhysioSettings();

        float eyeHeight = tracker.baseHeightMeters;
        float userScale = eyeHeight / designEyeHeight;
        float horizontalScale = userScale * settings.reachFactor;

        float handHeight = eyeHeight * restHandRatio;
        float lowHeight = handHeight - settings.flexionThresholdCm / 100f;
        float offset = settings.heightOffsetCm / 100f;

        foreach (Placement p in placements)
        {
            if (p.target == null) continue;

            Vector3 local = p.designLocalPos;
            Vector3 horizontal = new Vector3(local.x, 0f, local.z) * horizontalScale;

            Vector3 position = origin + facing * horizontal;
            float height = p.requiresFlexion ? lowHeight : local.y * userScale;
            position.y = Mathf.Max(minHeight, height + offset);

            p.target.SetPositionAndRotation(position, facing * p.designLocalRot);
        }
    }

    void OnDrawGizmosSelected()
    {
        Transform o = Origin;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(o.position, 0.15f);
        Gizmos.DrawRay(o.position, Quaternion.Euler(0f, o.eulerAngles.y, 0f) * Vector3.forward * 0.8f);
        Gizmos.DrawLine(o.position, o.position + Vector3.up * designEyeHeight);
    }
}