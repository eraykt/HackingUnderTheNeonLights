using UnityEngine;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject tooltipPanel;
    
    public BeatBarController beatBar;
    public StirBarController stirBar;
    
    [SerializeField]
    private TMPro.TextMeshProUGUI tooltipText;

    private void Awake()
    {
        Canvas.ForceUpdateCanvases();
        tooltipPanel.SetActive(false);
    }

    public void ShowTooltip(string message)
    {
        tooltipText.text = message;
        tooltipPanel.SetActive(true);
    }

    public void ReplaceTooltip(Vector2 position)
    {
        tooltipPanel.transform.position = position;
    }
    
    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
    }

}
