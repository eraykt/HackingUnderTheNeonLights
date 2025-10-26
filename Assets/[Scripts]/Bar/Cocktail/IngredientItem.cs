using UnityEngine;

namespace HUL.Bar
{
    [CreateAssetMenu(fileName = "Ingredient Action", menuName = "Bar/IngredientAction")]
    public class IngredientItem : ScriptableObject
    {
        public string ingredientName;
        public Ingredient.IngredientUnit ingredientUnit;
    }
}