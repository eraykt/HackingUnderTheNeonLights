using HUL.Bar;
using UnityEngine;
using UnityEngine.UI;

public class RecipeContentUi : MonoBehaviour
{
    public Image recipeImage;
    public TMPro.TextMeshProUGUI recipeNameText;
    public TMPro.TextMeshProUGUI recipeAmountText;
    public CocktailRecipe recipe;
    
    public void Initialize(CocktailRecipe recipe, int amount)
    {
        this.recipe = recipe;
        recipeImage.sprite = recipe.icon;
        recipeNameText.text = recipe.cocktailName;
        
        if (amount > 1)
        {
            recipeAmountText.text = amount + " Orders";
        }
        else
        {
            recipeAmountText.text = "1 Order";
        }
    }

    public string GetRecipeDetails()
    {
        string recipeDetails = recipe.cocktailName + "\n";
        
        foreach (var step in recipe.steps)
        {
            if (step.amount > 0)
            {
                recipeDetails += $"{step.amount} ({step.ingredient.ingredientUnit}) of {step.ingredient.ingredientName}\n";
            }
            else
            {
                recipeDetails += $"{step.ingredient.ingredientName}\n";
            }
        }
        
        return recipeDetails;
    }
}