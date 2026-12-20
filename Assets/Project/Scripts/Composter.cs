using TMPro;
using UnityEngine;

public class Composter : MonoBehaviour
{
    public TMP_Text counterText;
    public int count;

    void Start() => UpdateHUD();

    void OnTriggerStay(Collider other)
    {
        var item = other.GetComponentInParent<GardenItem>();
        if (item == null || item.itemType != GardenItemType.Fruit) return;

        var rb = item.GetComponent<Rigidbody>();
        if (rb != null && rb.isKinematic) return;

        count++;
        UpdateHUD();
        GardenEvents.RaiseFruitComposted();
        Destroy(item.gameObject);
    }

    void UpdateHUD()
    {
        if (counterText != null)
            counterText.text = $"Compost: {count}";
    }
}