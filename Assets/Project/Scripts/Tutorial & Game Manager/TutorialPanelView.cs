using System.Collections;
using TMPro;
using UnityEngine;

public class TutorialPanelView : MonoBehaviour
{
    [SerializeField] TutorialManager manager;

    [Header ("UI references")]
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] TMP_Text instructionText;
    [SerializeField] TMP_Text stepCounterText;
    [SerializeField] TMP_Text hintText;
    [SerializeField] GameObject hintRoot;
    [SerializeField] GameObject successTick;

    [Header ("Style")]
    [SerializeField] Color normalColor = Color.white;
    [SerializeField] Color successColor = new Color (0.55f, 1f, 0.65f);
    [SerializeField] float fadeSpeed = 2f;

    [Header ("Finish")]
    [SerializeField, TextArea] string finishedMessage = "Well done! You completed your first garden cycle!";
    [SerializeField] float finishedVisibleSeconds = 6f;

    float targetAlpha = 1f;
    bool finished;

    void OnEnable()
    {
        canvasGroup.alpha = 0f;
        hintRoot.SetActive(false);
        successTick.SetActive(false);
        if (manager == null) return;

        manager.StepStarted += OnStepStarted;
        manager.StepCompleted += OnStepCompleted;
        manager.HintShown += OnHintShown;
        manager.HintHidden += OnHintHidden;
        manager.Finished += OnFinished;
    }

    void OnDisable()
    {
        if (manager == null) return;
        manager.StepStarted -= OnStepStarted;
        manager.StepCompleted -= OnStepCompleted;
        manager.HintShown -= OnHintShown;
        manager.HintHidden -= OnHintHidden;
        manager.Finished -= OnFinished;
    }

    void Update()
    {
        canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);

        if (finished && targetAlpha == 0f && canvasGroup.alpha <= 0.001f)
            gameObject.SetActive(false);
    }

    void OnStepStarted(TutorialStep step, int index, int total)
    {
        instructionText.text = step.instruction;
        instructionText.color = normalColor;
        stepCounterText.text = $"Step {index + 1} / {total}";
        successTick.SetActive(false);
        hintRoot.SetActive(false);
    }

    void OnStepCompleted(TutorialStep step)
    {
        instructionText.color = successColor;
        successTick.SetActive(true);
    }

    void OnHintShown(TutorialStep step)
    {
        hintText.text = step.hint;
        hintRoot.SetActive(true);
    }

    void OnHintHidden()
    {
        hintRoot.SetActive(false);
    }

    void OnFinished()
    {
        finished = true;
        instructionText.text = finishedMessage;
        instructionText.color = successColor;
        stepCounterText.text = "";
        hintRoot.SetActive(false);
        successTick.SetActive(true);
        StartCoroutine(FadeOutLater());
    }

    IEnumerator FadeOutLater()
    {
        yield return new WaitForSeconds(finishedVisibleSeconds);
        targetAlpha = 0f;
    }
}