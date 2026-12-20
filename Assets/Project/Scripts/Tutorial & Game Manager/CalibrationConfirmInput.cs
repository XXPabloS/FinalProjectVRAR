using UnityEngine;

public class CalibrationConfirmInput : MonoBehaviour
{
    [SerializeField] RehabTracker tracker;
    [SerializeField] OVRInput.Button confirmButton = OVRInput.Button.One;
    [SerializeField] bool onlyOnce = true;

    bool done;

    void Update()
    {
        if (tracker == null || (onlyOnce && done)) return;

        if (OVRInput.GetDown(confirmButton))
        {
            tracker.CalibrateBaseHeight();
            done = true;
        }
    }
}