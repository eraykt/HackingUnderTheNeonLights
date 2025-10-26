using UnityEngine;

namespace HUL.Bar.CocktailHolders
{
    public class Shaker : CocktailHolder
    {
        public float shakeDuration = 3f;
        public float mashInterval = 0.5f;
        public float allowedDeviation = 0.2f;

        private float timer = 0f;

        private BeatBarController beatBar => PlayerControl.Instance.playerUIManager.beatBar;
        
        public override void CocktailHolderActionEnter()
        {
            EventManager.TriggerEvent(new EventManager.OnAnyUIPanelOpened(true));
            StartShake();
        }

        public void StartShake()
        {
            timer = shakeDuration;
            isAction = true;
            
            beatBar.OpenBar(mashInterval, allowedDeviation);
        }
        
        private void Update()
        {
            if (!isAction) return;

            timer -= Time.deltaTime;
            beatBar.UpdateText(timer.ToString("F1"));

            if (InputManager.Instance.GetGameInput(InputManager.InputType.CocktailHolderAction).pressed)
            {
                if (beatBar.TryMashHit(out float deviation))
                {
                    timer--;
                    beatBar.allowedDeviation -= 0.01f;
                }
                else
                {
                    timer++;
                    beatBar.allowedDeviation += 0.01f;
                }
            }

            if (timer <= 0f)
            {
                EndShake();
            }
        }

        void EndShake()
        {
            timer = 0;
            completed = true;

            beatBar.CloseBar();
            EventManager.TriggerEvent(new EventManager.OnAnyUIPanelOpened(false));
            
            isAction = false;
            
            CocktailManager.Instance.AddIngredient(cocktailContainerType.ingredientAction, 0);
            CocktailManager.Instance.ConvertIngredientToActionLog();
        }

        public override void CocktailHolderActionExit()
        {
        }
    }
}