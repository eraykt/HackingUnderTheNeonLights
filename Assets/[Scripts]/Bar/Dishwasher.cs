namespace HUL.Bar
{
    public class Dishwasher : Interactable
    {
        public override void Interact()
        {
            base.Interact();
            CocktailManager.Instance.ClearCurrentCocktailInstance();
        }
    }
}