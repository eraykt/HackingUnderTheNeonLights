using UnityEngine;

public abstract class Interactable : MonoBehaviour, ISpatialItem
{
    public Transform GetTransform() { return transform; }

    public Vector2Int? currentCell { get; set; }
    
    public bool currentlyInteractable = true;
    public bool canShowTooltip = true;
    public float maxInteractionDistance = 2f;

    public bool registerToGridOnEnable = true;
    
    public virtual void Interact()
    {
        canShowTooltip = false;
    }

    public virtual void DeInteract()
    {
        canShowTooltip = true;
    }
    
    private void OnEnable()
    {
        if (registerToGridOnEnable)
        {
            SpatialGridManager.Instance.interactGrid.AddObject(this);
        }
    }

    private void OnDisable()
    {
        SpatialGridManager.Instance.interactGrid.RemoveObject(this);
    }

    public virtual string GetTooltipText()
    {
        return $"{gameObject.name} {InputManager.Instance.GetGameInput(InputManager.InputType.Interact).binding.keyboard}";
    }
}
