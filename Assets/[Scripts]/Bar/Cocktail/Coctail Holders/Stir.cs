using System;

namespace HUL.Bar.CocktailHolders
{
    public class Stir : CocktailHolder
    {
        private StirBarController stirBar => PlayerControl.Instance.playerUIManager.stirBar;

        public float stirDuration = 5.0f;
        public float greenZoneWidth = 75.0f;

        public override void CocktailHolderActionEnter()
        {
            EventManager.TriggerEvent(new EventManager.OnAnyUIPanelOpened(true));
            isAction = true;
            stirBar.OpenBar(stirDuration, greenZoneWidth);
        }

        private void Update()
        {
            if (stirBar.UpdateStirBar() && isAction)
            {
                isAction = false;
                completed = true;
                stirBar.CloseBar();
                EventManager.TriggerEvent(new EventManager.OnAnyUIPanelOpened(false));
                
                CocktailManager.Instance.AddIngredient(cocktailContainerType.ingredientAction, 0);
                CocktailManager.Instance.ConvertIngredientToActionLog();
            }
        }


        public override void CocktailHolderActionExit()
        { }
    }
}