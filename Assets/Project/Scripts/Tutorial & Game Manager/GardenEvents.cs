using System;
using UnityEngine;

public static class GardenEvents
{
    public static event Action CalibrationCompleted;
    public static event Action <GardenItemType> ItemGrabbed;
    public static event Action <GardenItemType> ItemReleased;
    public static event Action SeedPlanted;
    public static event Action FruitGrown;
    public static event Action FruitComposted;

    public static void RaiseCalibrationCompleted() => CalibrationCompleted?.Invoke();
    public static void RaiseItemGrabbed(GardenItemType type) => ItemGrabbed?.Invoke(type);
    public static void RaiseItemReleased(GardenItemType type) => ItemReleased?.Invoke(type);
    public static void RaiseSeedPlanted() => SeedPlanted?.Invoke();
    public static void RaiseFruitGrown() => FruitGrown?.Invoke();
    public static void RaiseFruitComposted() => FruitComposted?.Invoke();

}