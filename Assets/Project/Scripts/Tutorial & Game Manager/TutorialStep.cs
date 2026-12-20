using UnityEngine;

public enum TutorialTrigger
{
    CalibrationCompleted,
    SeedGrabbed,
    SeedPlanted,
    WateringCanGrabbed,
    FruitGrown,
    FruitGrabbed,
    FruitComposted
}

[CreateAssetMenu (menuName = "Rehab/Tutorial Step", fileName = "TutorialStep")]
public class TutorialStep : ScriptableObject
{
    [TextArea(2, 4)] public string instruction;
    [TextArea(1, 3)] public string hint;
    public TutorialTrigger completionTrigger;
    public AudioClip completionClip;
}