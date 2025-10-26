using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractionSystem : MonoBehaviour
{
    private bool isInteractionSystemEnabled = true;
    public float interactionRadius;

    private Interactable currentInteractable;

    [HideInInspector]
    public PlayerControl playerControl;

    private PlayerUIManager playerUIManager => playerControl.playerUIManager;

    private readonly List<Interactable> _interactablesBuffer = new List<Interactable>();

    private void Start()
    {
        EventManager.RegisterEvent<EventManager.OnAnyUIPanelOpened>(OnAnyUIPanelOpened);
    }
    
    private void Update()
    {
        if (!isInteractionSystemEnabled) return;

        Interactable closest = null;
        float closestDistance = float.MaxValue;
        Vector2 playerPosition = playerControl.playerCharacter.transform.position.ToVector2();
        SpatialGridManager.Instance.interactGrid.GetNearbyObjects(playerPosition, _interactablesBuffer);

        foreach (Interactable interactable in _interactablesBuffer)
        {
            if (interactable.canShowTooltip)
            {
                float distance = Vector2.Distance(playerPosition, interactable.transform.position.ToVector2());

                if (distance <= interactionRadius && distance < closestDistance)
                {
                    closest = interactable;
                    closestDistance = distance;
                }
            }
        }

        currentInteractable = (closest && closestDistance <= interactionRadius && closest.maxInteractionDistance >= closestDistance) ? closest : null;

        if (currentInteractable)
        {
            playerUIManager.ReplaceTooltip(Camera.main.WorldToScreenPoint(currentInteractable.transform.position));
            playerUIManager.ShowTooltip(currentInteractable.GetTooltipText());

            if (InputManager.Instance.GetGameInput(InputManager.InputType.Interact).pressed && currentInteractable.currentlyInteractable)
            {
                currentInteractable.Interact();
            }
        }
        else
        {
            playerUIManager.HideTooltip();
        }

    }

    public void HandleInteractionSystemEnabled(bool enable)
    {
        if (!enable)
        {
            playerUIManager.HideTooltip();
        }
        
        isInteractionSystemEnabled = enable;
        EventManager.TriggerEvent(new EventManager.OnInteractionSystemEnabledChanged(enable));
    }
    
    private void OnAnyUIPanelOpened(EventManager.OnAnyUIPanelOpened obj)
    {
        HandleInteractionSystemEnabled(!obj.IsOpened);    
    }
}