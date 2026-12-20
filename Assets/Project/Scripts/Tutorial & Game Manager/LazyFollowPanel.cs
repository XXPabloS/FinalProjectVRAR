using UnityEngine;

public class LazyFollowPanel : MonoBehaviour
{
    [Header ("Target")]
    [SerializeField] Transform head;
    [SerializeField] float distance = 1.6f;
    [SerializeField] float heightBelowEyes = 0.15f;

    [Header ("Dead zones")]
    [SerializeField, Range(5f, 60f)] float yawDeadZoneDegrees = 25f;
    [SerializeField] float verticalDeadZoneMeters = 0.25f;

    [Header ("Smoothing")]
    [SerializeField] float yawSmoothTime = 0.6f;
    [SerializeField] float heightSmoothTime = 1.2f;
    [SerializeField] float positionSmoothTime = 0.2f;
    [SerializeField] float rotationDamping = 5f;

    [Header ("Look")]
    [SerializeField] float tiltTowardUserDegrees = 8f;

    float targetYaw, currentYaw, yawVelocity;
    float targetY, yVelocity;
    Vector3 xzVelocity;

    void Awake()
    {
        if (head == null && Camera.main != null) head = Camera.main.transform;
    }

    void OnEnable()
    {
        Recenter();
    }

    void Start()
    {
        Invoke(nameof(Recenter), 0.6f);
    }

    public void Recenter()
    {
        if (!TryGetHeadYaw(out float yaw)) yaw = head.eulerAngles.y;

        targetYaw = yaw;
        currentYaw = yaw;
        targetY = head.position.y - heightBelowEyes;
        yawVelocity = 0f;
        yVelocity = 0f;
        xzVelocity = Vector3.zero;

        transform.position = ComputeFlatTarget(currentYaw) + Vector3.up * targetY;
        FaceUser(true);
    }

    void LateUpdate()
    {
        // Yaw
        if (TryGetHeadYaw(out float headYaw) && Mathf.Abs(Mathf.DeltaAngle(targetYaw, headYaw)) > yawDeadZoneDegrees)
        {
            targetYaw = headYaw;
        }
        currentYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVelocity, yawSmoothTime);

        // Height
        float desiredY = head.position.y - heightBelowEyes;
        if (Mathf.Abs(desiredY - targetY) > verticalDeadZoneMeters) targetY = desiredY;

        // Position
        Vector3 pos = transform.position;
        Vector3 flat = Vector3.SmoothDamp(new Vector3(pos.x, 0f, pos.z), ComputeFlatTarget(currentYaw), ref xzVelocity, positionSmoothTime);

        float y = Mathf.SmoothDamp(pos.y, targetY, ref yVelocity, heightSmoothTime);
        transform.position = new Vector3(flat.x, y, flat.z);

        // Rotation
        FaceUser(false);
    }

    Vector3 ComputeFlatTarget(float yaw)
    {
        Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        return new Vector3(head.position.x, 0f, head.position.z) + dir * distance;
    }

    void FaceUser(bool instant)
    {
        Vector3 away = transform.position - head.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(away.normalized) * Quaternion.Euler(tiltTowardUserDegrees, 0f, 0f);

        if (instant)
            transform.rotation = look;
        else
            transform.rotation = Quaternion.Slerp(transform.rotation, look, rotationDamping * Time.deltaTime);
    }

    bool TryGetHeadYaw(out float yaw)
    {
        yaw = 0f;
        Vector3 f = head.forward;
        f.y = 0f;

        if (f.sqrMagnitude < 0.05f) return false;

        yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
        return true;
    }
}