using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PhysioMenuView : MonoBehaviour
{
    [Serializable]
    public class SliderField
    {
        public Slider slider;
        public TMP_Text valueText;
        public string format = "{0:F0}";

        [Header("Help")]
        public TMP_Text descriptionText;
        [TextArea(1, 3)] public string description;
    }

    [SerializeField] GameObject menuRoot;
    [SerializeField] RehabTracker tracker;
    [SerializeField] TMP_Text baseHeightText;

    [Header("Sliders")]
    [SerializeField] SliderField flexion;
    [SerializeField] SliderField waterDrops;
    [SerializeField] SliderField reach;
    [SerializeField] SliderField heightOffset;

    [Header("Buttons")]
    [SerializeField] Button recalibrateButton;
    [SerializeField] Button saveButton;
    [SerializeField] Button resetButton;
    [SerializeField] Button closeButton;
    [SerializeField] Button openButton;

    [Header("Open")]
    [SerializeField] KeyCode openKey = KeyCode.F1;
    [SerializeField] float holdSeconds = 1.5f;
    [SerializeField] bool openOnStart = true;

    PhysioSettingsStore store;
    float holdTimer;
    bool toggled;

    void OnEnable() => GardenEvents.CalibrationCompleted += ShowBaseHeight;

    void OnDisable() => GardenEvents.CalibrationCompleted -= ShowBaseHeight;

    void Start()
    {
        store = PhysioSettingsStore.Instance;
        if (store == null)
        {
            Debug.LogError("PhysioMenuView: no PhysioSettingsStore in the scene.", this);
            enabled = false;
            return;
        }

        Bind(flexion, v => store.Current.flexionThresholdCm = v);
        Bind(waterDrops, v => store.Current.waterDropsToGrow = Mathf.RoundToInt(v));
        Bind(reach, v => store.Current.reachFactor = v);
        Bind(heightOffset, v => store.Current.heightOffsetCm = v);

        ShowDescription(flexion);
        ShowDescription(waterDrops);
        ShowDescription(reach);
        ShowDescription(heightOffset);

        recalibrateButton.onClick.AddListener(tracker.CalibrateBaseHeight);
        saveButton.onClick.AddListener(store.Save);
        resetButton.onClick.AddListener(() => { store.ResetToDefaults(); Refresh(); });
        closeButton.onClick.AddListener(Close);
        if (openButton != null) openButton.onClick.AddListener(Open);

        if (openOnStart) Open();
        else Close();
    }

    void Update()
    {
        bool held = Input.GetKey(openKey);

        if (!held)
        {
            holdTimer = 0f;
            toggled = false;
            return;
        }

        if (toggled) return;

        holdTimer += Time.unscaledDeltaTime;
        if (holdTimer < holdSeconds) return;

        toggled = true;
        Toggle();
    }

    public void Open()
    {
        Refresh();
        menuRoot.SetActive(true);
        if (openButton != null) openButton.gameObject.SetActive(false);
    }

    public void Close()
    {
        menuRoot.SetActive(false);
        if (openButton != null) openButton.gameObject.SetActive(true);
    }

    public void Toggle()
    {
        if (menuRoot.activeSelf) Close();
        else Open();
    }

    void Bind(SliderField field, Action<float> apply)
    {
        field.slider.onValueChanged.AddListener(value =>
        {
            apply(value);
            ShowValue(field, value);
            store.NotifyChanged();
        });
    }

    void Refresh()
    {
        PhysioSettings s = store.Current;

        SetSlider(flexion, s.flexionThresholdCm);
        SetSlider(waterDrops, s.waterDropsToGrow);
        SetSlider(reach, s.reachFactor);
        SetSlider(heightOffset, s.heightOffsetCm);

        ShowBaseHeight();
    }

    void ShowBaseHeight()
    {
        if (baseHeightText != null)
            baseHeightText.text = $"Base height: {tracker.baseHeightMeters:F2} m";
    }

    void ShowDescription(SliderField field)
    {
        if (field.descriptionText != null) field.descriptionText.text = field.description;
    }

    void SetSlider(SliderField field, float value)
    {
        field.slider.SetValueWithoutNotify(value);
        ShowValue(field, value);
    }

    void ShowValue(SliderField field, float value)
    {
        if (field.valueText != null) field.valueText.text = string.Format(field.format, value);
    }
}