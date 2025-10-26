using System.Collections.Generic;
using System.Linq;
using HUL.Bar;
using UnityEngine;

public class CocktailManager : Manager<CocktailManager>
{
    [SerializeField]
    private Dishwasher dishwasher;

    public CocktailInstance currentCocktailInstance;

    public CocktailHolder currentCocktailHolder { get; private set; }

    private Dictionary<IngredientItem, int> ingredientAmounts = new Dictionary<IngredientItem, int>();

    private bool canAction = true;

    public RectTransform visualization;
    private float visualizationHeight = 300f;
    private float visualizationCurrent;


    protected override void Awake()
    {
        base.Awake();
        EventManager.RegisterEvent<EventManager.OnAnyUIPanelOpened>(isOpened => canAction = !isOpened.IsOpened);
    }

    private void Update()
    {
        if (currentCocktailInstance.ingredientActionLogs.Count > 0 &&
            currentCocktailInstance.ingredientActionLogs[0].ingredient is Ingredient && canAction)
        {
            if (InputManager.Instance.GetGameInput(InputManager.InputType.CocktailHolderAction).pressed &&
                !currentCocktailHolder.isAction && !currentCocktailHolder.completed)
            {
                currentCocktailHolder?.CocktailHolderActionEnter();
            }

            // if (InputManager.Instance.GetGameInput(InputManager.InputType.CocktailHolderAction).released)
            // {
            //     currentCocktailHolder?.CocktailHolderActionExit();
            // }
        }

    }

    public int CalculateScore(CocktailRecipe targetRecipe, CocktailInstance playerCocktail)
    {
        int score = 100;

        if (targetRecipe.containerType != playerCocktail.cocktailContainer.containerType)
        {
            score -= 20;
        }

        var expectedSteps = targetRecipe.steps;
        var actualSteps = playerCocktail.ingredientActionLogs;

        for (int i = 0; i < expectedSteps.Count; i++)
        {
            if (i >= actualSteps.Count)
            {
                return 0;
            }

            var expected = expectedSteps[i];
            var actual = actualSteps[i];

            bool isIngredient = expected.ingredient is Ingredient;

            if (expected.isOrderImportant)
            {
                if (expected.ingredient != actual.ingredient)
                    return 0;

                int amountDelta = Mathf.Abs(expected.amount - actual.amount);
                {
                    score -= amountDelta * 3;
                }
            }
            else
            {
                bool matchFound = false;
                foreach (var step in actualSteps)
                {
                    if (step.ingredient == expected.ingredient)
                    {
                        matchFound = true;

                        if (isIngredient)
                        {
                            int amountDelta = Mathf.Abs(expected.amount - step.amount);
                            score -= amountDelta * 3;
                        }

                        break;
                    }
                }

                if (!matchFound)
                {
                    return 0;
                }
            }
        }

        return Mathf.Clamp(score, 0, 100);
    }

    public void CreateNewCocktailInstance(CocktailHolder cocktailHolder)
    {
        dishwasher.canShowTooltip = true;

        currentCocktailHolder = cocktailHolder;
        currentCocktailInstance = new CocktailInstance
        {
            cocktailContainer = cocktailHolder.cocktailContainerType,
            ingredientActionLogs = new List<IngredientActionLog>()
        };
    }

    public void UseCocktailHolder(CocktailHolder cocktailHolder)
    {
        if (!currentCocktailHolder)
        {
            CreateNewCocktailInstance(cocktailHolder);
        }
        else
        {
            currentCocktailHolder.DeInteract();
            currentCocktailHolder = cocktailHolder;
            currentCocktailInstance.cocktailContainer = cocktailHolder.cocktailContainerType;
        }
    }

    public void AddIngredient(IngredientItem ingredient, int amount)
    {
        if (!ingredientAmounts.TryAdd(ingredient, amount))
        {
            ingredientAmounts[ingredient] += amount;
        }
    }

    public void ConvertIngredientToActionLog()
    {
        foreach (var ingredientAmount in ingredientAmounts)
        {
            var item = ingredientAmount.Key;
            int amount = ingredientAmount.Value;

            bool isIngredient = item is Ingredient;

            if (isIngredient)
            {
                var existingLog = currentCocktailInstance.ingredientActionLogs.Find(log =>
                    log.ingredient == item
                );

                if (existingLog != null)
                {
                    existingLog.amount += amount;
                    currentCocktailInstance.ingredientActionLogs.RemoveAll(log => !(log.ingredient is Ingredient));
                }
                else
                {
                    currentCocktailInstance.ingredientActionLogs.Add(new IngredientActionLog
                    {
                        ingredient = item,
                        amount = amount
                    });
                }
            }
            else
            {
                bool alreadyLogged = currentCocktailInstance.ingredientActionLogs.Any(log =>
                    log.ingredient == item && !(item is Ingredient)
                );

                if (alreadyLogged)
                {
                    continue;
                }

                currentCocktailInstance.ingredientActionLogs.Add(new IngredientActionLog
                {
                    ingredient = item,
                    amount = amount
                });
            }
        }

        ingredientAmounts.Clear();
    }

    public void ClearCurrentCocktailInstance()
    {
        dishwasher.canShowTooltip = false;
        currentCocktailInstance.ResetCocktail();
        ingredientAmounts.Clear();
        currentCocktailHolder.DeInteract();
        currentCocktailHolder = null;
    }

    // public void SetHeight(float amount)
    // {
    //     visualizationCurrent += amount;
    //     visualizationCurrent = Mathf.Clamp(visualizationCurrent, 0f, visualizationHeight);
    //
    //     float fillRatio = Mathf.Clamp01(visualizationCurrent / visualizationHeight * 2);
    //
    //     Vector2 size = visualization.sizeDelta;
    //     size.y = fillRatio * visualizationHeight;
    //     visualization.sizeDelta = size;
    // }

    [System.Serializable]
    public class CocktailInstance
    {
        public CocktailContainer cocktailContainer;
        public List<IngredientActionLog> ingredientActionLogs;

        public void ResetCocktail()
        {
            cocktailContainer = null;
            ingredientActionLogs = new List<IngredientActionLog>();
        }
    }
}