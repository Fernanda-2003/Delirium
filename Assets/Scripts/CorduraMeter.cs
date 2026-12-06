using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Slider))]
public class CorduraMeter : MonoBehaviour
{
    [Header("Referencias UI")]
    public Image fillImage;
    public Slider slider;
    public TextMeshProUGUI valueText;

    void Start()
    {
        if (slider == null) slider = GetComponent<Slider>();
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.wholeNumbers = true;
        slider.interactable = false;
    }

    void Update()
    {
        UpdateMeter();
    }

    void UpdateMeter()
    {
        if (GameState.Instance == null) return;

        float pct = Mathf.Clamp01(GameState.Instance.cordura / 100f);

        if (fillImage != null)
            fillImage.fillAmount = pct;

        slider.value = GameState.Instance.cordura;

        if (valueText != null && slider.handleRect != null)
        {
            valueText.text = GameState.Instance.cordura + "%";
            Vector3 pos = slider.handleRect.position;
            pos.y += 20f;
            valueText.rectTransform.position = pos;
        }
    }
}
