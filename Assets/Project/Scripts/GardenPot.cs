using UnityEngine;

public class GardenPot : MonoBehaviour
{
    enum PotState { Empty, Sprout, Fruit }

    [SerializeField] GameObject sprout;
    [SerializeField] GameObject apple;
    [SerializeField] int WaterDrops = 25;

    int RequiredDrops => PhysioSettingsStore.Instance != null
        ? PhysioSettingsStore.Instance.Current.waterDropsToGrow
        : WaterDrops;

    PotState state = PotState.Empty;
    int drops = 0;

    void Start()
    {
        sprout.SetActive(false);
        apple.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (state != PotState.Empty) return;

        GardenItem item = other.GetComponentInParent<GardenItem>();
        if (item == null || item.itemType != GardenItemType.Seed) return;

        Plant(item.gameObject);
    }

    void OnParticleCollision(GameObject other)
    {
        if (state != PotState.Sprout) return;
        if (other.GetComponentInParent<WateringCan>() == null) return;

        ++drops;
        if (drops >= RequiredDrops) GrowApple();
    }

    void Plant(GameObject seed)
    {
        Destroy(seed);
        sprout.SetActive(true);
        state = PotState.Sprout;
        GardenEvents.RaiseSeedPlanted();
    }

    void GrowApple()
    {
        sprout.SetActive(false);
        apple.SetActive(true);
        state = PotState.Fruit;
        GardenEvents.RaiseFruitGrown();
    }
}