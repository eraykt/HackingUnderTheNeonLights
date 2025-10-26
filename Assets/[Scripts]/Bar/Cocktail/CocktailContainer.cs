using UnityEngine;

namespace HUL.Bar
{
    [CreateAssetMenu(menuName = "Bar/CocktailContainer")]
    public class CocktailContainer : ScriptableObject
    {
        public string containerName;
        public ContainerType containerType;
        public IngredientItem ingredientAction;
        public int capacity;
    }
    
    public enum ContainerType
    {
        SmallGlass,
        Shaker,
    }
}