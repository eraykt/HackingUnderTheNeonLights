using HUL.UI;

namespace HUL.Bar
{
    public class BarCabinet : Interactable
    {
        private IngredientPanelUI ingredientPanel;

        private void Awake()
        {
            ingredientPanel = GetComponent<IngredientPanelUI>();
        }

        public override void Interact()
        {
            base.Interact();
            
            ingredientPanel.OpenPanel();
        }

        public override string GetTooltipText()
        {
            return "Open ingredients menu with " + InputManager.Instance.GetGameInput(InputManager.InputType.Interact).binding.keyboard;
        }
    }
}