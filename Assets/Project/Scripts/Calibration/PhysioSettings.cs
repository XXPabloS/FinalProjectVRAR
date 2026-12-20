using System;

[Serializable]
public class PhysioSettings
{
    public float flexionThresholdCm = 15f;
    public int waterDropsToGrow = 25;
    public float reachFactor = 1f;
    public float heightOffsetCm = 0f;
}