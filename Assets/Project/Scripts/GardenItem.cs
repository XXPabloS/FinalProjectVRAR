using UnityEngine;

public enum GardenItemType
{
    Seed,
    WateringCan,
    Fruit
}

public class GardenItem : MonoBehaviour
{
    public GardenItemType itemType;
}