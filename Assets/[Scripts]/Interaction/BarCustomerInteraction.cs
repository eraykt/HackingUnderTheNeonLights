using HUL.Bar;
using HUL.Information;

public class BarCustomerInteraction : Interactable
{
    private string cocktailName;
    private BarCustomer customerAgent;

    public void InitializeInteraction(BarCustomer agent)
    {
        customerAgent = agent;
        SpatialGridManager.Instance.interactGrid.AddObject(this);
        CocktailRecipe cocktail = BarInformationManager.Instance.GetCurrentLevelData().cocktails.GetRandomElement();
        cocktailName = cocktail.cocktailName;
        agent.SetRecipe(cocktail);
        
        canShowTooltip = true;
        currentlyInteractable = true;
    }

    public override void Interact()
    {
        base.Interact();

        switch (customerAgent.stateMachine.CurrentState)
        {
            case BarCustomerState.Seated:
                BarInformationManager.Instance.AddCustomerOrder(customerAgent.GetRecipe);
                customerAgent.stateMachine.ChangeState(BarCustomerState.Ordered);
                break;
            
            case BarCustomerState.Ordered:
                customerAgent.ReceiveDrink(CocktailManager.Instance.currentCocktailInstance);
                break;
        }
    }


    public override string GetTooltipText()
    {
        return "Can I get " + cocktailName + " please? " +
               InputManager.Instance.GetGameInput(InputManager.InputType.Interact).binding.keyboard;
    }
}