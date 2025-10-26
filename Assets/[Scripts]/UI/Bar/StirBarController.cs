using UnityEngine;

public class StirBarController : MonoBehaviour
{
    [Header("UI")]
    public RectTransform barCursor;
    public RectTransform barTrack;
    public RectTransform greenZone;
    public TMPro.TextMeshProUGUI barText;

    [Header("Stir Settings")]
    public float moveSpeed = 200f;
    public float returnSpeed = 150f;

    private float currentTime;
    private Vector2 barStartPos;
    private float leftBound, rightBound;

    void Start()
    {
        barStartPos = barCursor.anchoredPosition;

        float halfWidth = barTrack.rect.width / 2f;
        leftBound = -halfWidth;
        rightBound = halfWidth;
    }

    public bool UpdateStirBar()
    {
        float delta = InputManager.Instance.GetGameInput(InputManager.InputType.CocktailHolderAction).held ? moveSpeed : -returnSpeed;
        barCursor.anchoredPosition += new Vector2(delta * Time.deltaTime, 0);

        float x = Mathf.Clamp(barCursor.anchoredPosition.x, leftBound, rightBound);
        barCursor.anchoredPosition = new Vector2(x, barCursor.anchoredPosition.y);

        if (IsCursorInGreenZone())
        {
            currentTime -= Time.deltaTime;
            float newWidth = greenZone.sizeDelta.x - (Time.deltaTime * 10f);
            greenZone.sizeDelta = new Vector2(Mathf.Max(newWidth, 10f), greenZone.sizeDelta.y);
            barText.text = $"{currentTime:F1}";
        }

        if (currentTime <= 0f)
        {
            return true;
        }
        
        return false;
    }

    public void OpenBar(float time, float greenZoneWidth)
    {
        currentTime = time;
        barText.text = $"{currentTime:F1}";
        greenZone.sizeDelta = new Vector2(greenZoneWidth, greenZone.sizeDelta.y);
        gameObject.SetActive(true);
    }
    
    public void CloseBar()
    {
        gameObject.SetActive(false);
    }


    bool IsCursorInGreenZone()
    {
        float cursorX = barCursor.anchoredPosition.x;
        float greenLeft = greenZone.anchoredPosition.x - greenZone.rect.width / 2f;
        float greenRight = greenZone.anchoredPosition.x + greenZone.rect.width / 2f;
        return cursorX >= greenLeft && cursorX <= greenRight;
    }
}