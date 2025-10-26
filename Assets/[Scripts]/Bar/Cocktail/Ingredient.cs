using UnityEngine;

namespace HUL.Bar
{
    [CreateAssetMenu(fileName = "New Ingredient", menuName = "Bar/Ingredient")]
    public class Ingredient : IngredientItem
    {
        public Sprite icon;
        public IngredientType ingredientType;
        
        [TextArea(3, 10)]
        public string description;
        
        public enum IngredientUnit
        {
            ml,
            pcs,
            sec,
            pump
        }
        
        public enum IngredientType
        {
            Spirits,
            Mixers,
            Syrups,
            Garnishes,
            Modifiers
        }
    }
}