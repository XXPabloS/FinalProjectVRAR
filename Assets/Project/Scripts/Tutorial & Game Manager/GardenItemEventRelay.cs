using System.Collections;
using Oculus.Interaction;
using UnityEngine;

[RequireComponent(typeof(GardenItem))]
public class GardenItemEventRelay : MonoBehaviour
{
    [SerializeField] PointableElement pointable;
    [Header ("Fruit")]
    [SerializeField] bool detachFromParentOnGrab;
    [SerializeField] bool enablePhysicsOnRelease;

    GardenItem item;
    Rigidbody rb;
    int selecting;

    void Awake()
    {
        item = GetComponent<GardenItem>();
        rb = GetComponent<Rigidbody>();
        if (pointable == null) pointable = GetComponentInChildren<PointableElement>(true);
    }

    void OnEnable()
    {
        selecting = 0;
        if (pointable != null) pointable.WhenPointerEventRaised += OnPointerEvent;
    }

    void OnDisable()
    {
        if (pointable != null) pointable.WhenPointerEventRaised -= OnPointerEvent;
    }

    void OnPointerEvent(PointerEvent evt)
    {
        switch (evt.Type)
        {
            case PointerEventType.Select:
                selecting++;
                if (selecting == 1) HandleGrabbed();
                break;

            case PointerEventType.Unselect:

            case PointerEventType.Cancel:
                if (selecting == 0) break;
                selecting--;
                if (selecting == 0) HandleReleased();
                break;
        }
    }

    void HandleGrabbed()
    {
        if (detachFromParentOnGrab && transform.parent != null) transform.SetParent(null, true);

        GardenEvents.RaiseItemGrabbed(item.itemType);
    }

    void HandleReleased()
    {
        if (enablePhysicsOnRelease && rb != null && isActiveAndEnabled) StartCoroutine(RestorePhysicsNextFrame());

        GardenEvents.RaiseItemReleased(item.itemType);
    }
    IEnumerator RestorePhysicsNextFrame()
    {
        yield return null;
        if (rb != null && selecting == 0)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}