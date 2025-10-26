using System;
using HUL.Bar;
using UnityEngine;
using UnityEngine.UI;

namespace HUL.UI
{
    public class IngredientContentUI : MonoBehaviour
    {
        [SerializeField]
        private Image ingredientImage;

        [SerializeField]
        private TMPro.TextMeshProUGUI ingredientNameText;

        [SerializeField]
        private TMPro.TextMeshProUGUI amountText;

        public Ingredient ingredient { get; private set; }
        
        private float amount;
        private float sessionAmount;
        private int amountMultiplier;

        public void Initialize(Ingredient ingredient)
        {
            this.ingredient = ingredient;

            ingredientImage.sprite = ingredient.icon;
            ingredientNameText.text = ingredient.ingredientName;

            switch (ingredient.ingredientUnit)
            {
                case Ingredient.IngredientUnit.ml:
                    amountMultiplier = 10;
                    break;
                case Ingredient.IngredientUnit.pcs:
                    amountMultiplier = 3;
                    break;
                case Ingredient.IngredientUnit.pump:
                    amountMultiplier = 3;
                    break;
            }
            
            UpdateAmountText();
        }

        public void Pour()
        {
            amount += amountMultiplier * Time.deltaTime;
            sessionAmount += amountMultiplier * Time.deltaTime;
            UpdateAmountText();
            // CocktailManager.Instance.SetHeight(sessionAmount);
        }

        public void SaveAmount()
        {
            CocktailManager.Instance.AddIngredient(ingredient, Mathf.RoundToInt(sessionAmount));
            sessionAmount = 0;
        }
        
        private void UpdateAmountText()
        {
            amountText.text = Mathf.RoundToInt(amount) + " " + ingredient.ingredientUnit;
        }
    }
}