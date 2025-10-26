using System.Collections.Generic;
using UnityEngine;

namespace HUL.Bar
{
    [CreateAssetMenu(menuName = "Bar/Cocktail Recipe")]
    public class CocktailRecipe : ScriptableObject
    {
        public string cocktailName;
        public Sprite icon;
        public ContainerType containerType;
        public List<IngredientStep> steps;
    }
}