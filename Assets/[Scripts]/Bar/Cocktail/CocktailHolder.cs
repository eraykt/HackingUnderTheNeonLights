using HUL.Bar;
using UnityEngine;

public abstract class CocktailHolder : Interactable
{
    public CocktailContainer cocktailContainerType;

    private GameObject visual;
    
    public bool isAction, completed;
    
    private void Awake()
    {
        visual = transform.GetChild(0).gameObject;
    }
    
    public override void Interact()
    {
        base.Interact();
        visual.SetActive(false);
        CocktailManager.Instance.UseCocktailHolder(this);
    }

    public override void DeInteract()
    {
        base.DeInteract();
        completed = false;
        isAction = false;
        visual.SetActive(true);
    }

    public virtual void CocktailHolderActionEnter()
    {
    }

    public virtual void CocktailHolderActionExit()
    {
    }

    public override string GetTooltipText()
    {
        if (CocktailManager.Instance.currentCocktailInstance.ingredientActionLogs.Count > 0)
        {
            return "Pour into " + cocktailContainerType.containerName + " with "
                   + InputManager.Instance.GetGameInput(InputManager.InputType.Interact).binding.keyboard;
        }

        return "Take " + cocktailContainerType.containerName + " with "
               + InputManager.Instance.GetGameInput(InputManager.InputType.Interact).binding.keyboard;
    }
}