using System;
using UnityEngine;
using UnityEngine.UI;

public class BeatBarController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private RectTransform beatBar;
    [SerializeField]
    private RectTransform beatTrack;
    [SerializeField]
    private TMPro.TextMeshProUGUI text;


    [Header("Tempo Settings")]
    [SerializeField]
    private float mashInterval = 0.5f;
    [SerializeField]
    private float barRange = 300f;

    [Header("Feedback")]
    [SerializeField]
    private Image barImage;
    [SerializeField]
    private Color normalColor = Color.white;
    [SerializeField]
    private Color successColor = Color.green;
    [SerializeField]
    private float flashDuration = 0.2f;

    private float beatTimer = 0f;
    private bool flashSuccess = false;
    private float flashTimer = 0f;

    public float CurrentBarPosition => Mathf.PingPong(beatTimer / mashInterval, 1f);

    [SerializeField]
    private RectTransform idealZone;
    public float allowedDeviation = 0.2f;


    private void Start()
    { }

    void Update()
    {
        AnimateBeatBar();

        if (flashSuccess)
        {
            flashTimer += Time.deltaTime;
            if (flashTimer >= flashDuration)
            {
                barImage.color = normalColor;
                flashSuccess = false;
            }
        }
    }

    private void AnimateBeatBar()
    {
        beatTimer += Time.deltaTime;

        float t = Mathf.PingPong(beatTimer / mashInterval, 1f);
        float x = Mathf.Lerp(-barRange, barRange, t);

        if (beatBar != null)
            beatBar.anchoredPosition = new Vector2(x, beatBar.anchoredPosition.y);
    }

    public bool TryMashHit(out float deviation)
    {
        float t = Mathf.PingPong(beatTimer / mashInterval, 1f);
        deviation = Mathf.Abs(t - 0.5f);
        UpdateIdealZone();

        if (deviation <= allowedDeviation)
        {
            TriggerSuccessFlash();
            return true;
        }
        TriggerFailFlash();
        return false;
    }

    private void TriggerSuccessFlash()
    {
        barImage.color = successColor;
        flashSuccess = true;
        flashTimer = 0f;
    }
    
    private void TriggerFailFlash()
    {
        barImage.color = Color.red;
        flashSuccess = true;
        flashTimer = 0f;
    }

    public void ResetBar()
    {
        beatTimer = 0f;
        barImage.color = normalColor;
    }

    public void OpenBar(float mash, float dev)
    {
        mashInterval = mash;
        allowedDeviation = dev;

        UpdateIdealZone();

        ResetBar();

        gameObject.SetActive(true);
    }
    private void UpdateIdealZone()
    {
        float proportion = allowedDeviation / 0.5f;
        float zoneWidth = proportion * barRange * 2f;

        idealZone.sizeDelta = new Vector2(zoneWidth, idealZone.sizeDelta.y);
        idealZone.anchoredPosition = Vector2.zero;
    }

    public void CloseBar()
    {
        gameObject.SetActive(false);
        ResetBar();
    }

    public void UpdateText(string newText)
    {
        text.text = newText;
    }
}