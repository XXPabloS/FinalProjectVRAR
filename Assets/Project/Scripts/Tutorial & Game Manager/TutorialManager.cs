using System;
using System.Collections;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] TutorialStep[] steps;
    [SerializeField] bool autoStart = true;

    [Header ("Timing")]
    [SerializeField] float advanceDelay = 1.5f;
    [SerializeField] float idleHintDelay = 20f;

    [Header ("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip defaultCompleteClip;

    public event Action <TutorialStep, int, int> StepStarted;
    public event Action <TutorialStep> StepCompleted;
    public event Action <TutorialStep> HintShown;
    public event Action HintHidden;
    public event Action Finished;

    int index = -1;
    bool running, stepDone, hintVisible;
    float idleTimer;

    void OnEnable()
    {
        GardenEvents.CalibrationCompleted += OnCalibrated;
        GardenEvents.ItemGrabbed += OnItemGrabbed;
        GardenEvents.ItemReleased += OnItemReleased;
        GardenEvents.SeedPlanted += OnSeedPlanted;
        GardenEvents.FruitGrown += OnFruitGrown;
        GardenEvents.FruitComposted += OnFruitComposted;
    }

    void OnDisable()
    {
        GardenEvents.CalibrationCompleted -= OnCalibrated;
        GardenEvents.ItemGrabbed -= OnItemGrabbed;
        GardenEvents.ItemReleased -= OnItemReleased;
        GardenEvents.SeedPlanted -= OnSeedPlanted;
        GardenEvents.FruitGrown -= OnFruitGrown;
        GardenEvents.FruitComposted -= OnFruitComposted;
    }

    void Start()
    {
        if (autoStart) StartTutorial();
    }

    void Update()
    {
        if (!running || stepDone || hintVisible) return;

        idleTimer += Time.deltaTime;
        if (idleTimer >= idleHintDelay && !string.IsNullOrWhiteSpace(steps[index].hint))
        {
            hintVisible = true;
            HintShown?.Invoke(steps[index]);
        }
    }

    public void StartTutorial()
    {
        StopAllCoroutines();
        if (steps == null || steps.Length == 0)
        {
            Debug.LogWarning("TutorialManager: no steps assigned.", this);
            return;
        }

        running = true;
        GoToStep(0);
    }

    void OnCalibrated() => Notify(TutorialTrigger.CalibrationCompleted);
    void OnSeedPlanted() => Notify(TutorialTrigger.SeedPlanted);
    void OnFruitGrown() => Notify(TutorialTrigger.FruitGrown);
    void OnFruitComposted() => Notify(TutorialTrigger.FruitComposted); 
    void OnItemReleased(GardenItemType type) => RegisterActivity();

    void OnItemGrabbed(GardenItemType type)
    {
        switch (type)
        {
            case GardenItemType.Seed: Notify(TutorialTrigger.SeedGrabbed); break;
            case GardenItemType.WateringCan: Notify(TutorialTrigger.WateringCanGrabbed); break;
            case GardenItemType.Fruit: Notify(TutorialTrigger.FruitGrabbed); break;
        }
    }

    void Notify(TutorialTrigger trigger)
    {
        if (!running || stepDone || index < 0) return;
        if (steps[index].completionTrigger == trigger) CompleteStep();
    }

    void GoToStep(int next)
    {
        if (next >= steps.Length)
        {
            running = false;
            Finished?.Invoke();
            return;
        }

        index = next;
        stepDone = false;
        idleTimer = 0f;
        HideHint();
        StepStarted?.Invoke(steps[index], index, steps.Length);
    }

    void CompleteStep()
    {
        stepDone = true;
        HideHint();

        TutorialStep step = steps[index];
        AudioClip clip = step.completionClip != null ? step.completionClip : defaultCompleteClip;
        if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);

        StepCompleted?.Invoke(step);
        StartCoroutine(AdvanceAfterDelay());
    }

    IEnumerator AdvanceAfterDelay()
    {
        yield return new WaitForSeconds(advanceDelay);
        GoToStep(index + 1);
    }

    void RegisterActivity()
    {
        idleTimer = 0f;
        HideHint();
    }

    void HideHint()
    {
        if (!hintVisible) return;
        hintVisible = false;
        HintHidden?.Invoke();
    }
}