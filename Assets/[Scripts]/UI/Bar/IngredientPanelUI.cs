using System.Collections.Generic;
using HUL.Bar;
using HUL.Information;
using UnityEngine;
using UnityEngine.UI;

namespace HUL.UI
{
    public class IngredientPanelUI : MonoBehaviour
    {
        private BarCabinet barCabinet;

        [SerializeField]
        private GameObject ingredientPanel;

        [SerializeField]
        private IngredientContentUI ingredientContentUIPrefab;

        [SerializeField]
        private RecipeContentUi recipeContentUIPrefab;

        [SerializeField]
        private Transform ingredientContainer;

        [SerializeField]
        private Transform customerOrderContainer;

        private readonly List<IngredientContentUI> ingredientItems = new List<IngredientContentUI>();
        private readonly List<RecipeContentUi> orderItems = new List<RecipeContentUi>();

        public int selectedIngredientIndex = 0;
        public int selectedOrderIndex = 0;

        private int ingredientItemsCount;
        private int orderItemsCount;

        public float ver;

        private bool showIngredient = true;

        public Image mainImage;
        public TMPro.TextMeshProUGUI title;
        public TMPro.TextMeshProUGUI description;

        private bool isPanelOpen;

        private void Awake()
        {
            barCabinet = GetComponent<BarCabinet>();
        }

        private void Update()
        {
            if (isPanelOpen)
            {
                if (Input.GetKeyDown(KeyCode.UpArrow))
                {
                    selectedIngredientIndex = (selectedIngredientIndex + 1) % ingredientItemsCount;
                    DrawIngredients();
                }
                if (Input.GetKeyDown(KeyCode.DownArrow))
                {
                    selectedIngredientIndex = (selectedIngredientIndex - 1 + ingredientItemsCount) % ingredientItemsCount;
                    DrawIngredients();
                }
                if (Input.GetKeyDown(KeyCode.W))
                {
                    selectedOrderIndex = (selectedOrderIndex + 1) % orderItemsCount;
                    DrawOrders();
                }
                if (Input.GetKeyDown(KeyCode.S))
                {
                    selectedOrderIndex = (selectedOrderIndex - 1 + orderItemsCount) % orderItemsCount;
                    DrawOrders();
                }
                if (InputManager.Instance.GetGameInput(InputManager.InputType.Pause).pressed)
                {
                    ClosePanel();
                }
                if (InputManager.Instance.GetGameInput(InputManager.InputType.Interact).pressed)
                {
                    if (showIngredient)
                    {
                        showIngredient = false;
                        DrawOrders();
                    }
                    else
                    {
                        showIngredient = true;
                        DrawIngredients();
                    }
                }

                if (InputManager.Instance.GetGameInput(InputManager.InputType.CocktailHolderAction).held)
                {
                    ingredientItems[selectedIngredientIndex].Pour();
                }
                else if (InputManager.Instance.GetGameInput(InputManager.InputType.CocktailHolderAction).released)
                {
                    ingredientItems[selectedIngredientIndex].SaveAmount();
                }
            }
        }

        public void OpenPanel()
        {
            foreach (Ingredient ingredient in BarInformationManager.Instance.GetCurrentLevelData().ingredients)
            {
                GameObject go = Instantiate(ingredientContentUIPrefab.gameObject, ingredientContainer);
                IngredientContentUI contentUI = go.GetComponent<IngredientContentUI>();
                contentUI.Initialize(ingredient);
                ingredientItems.Add(contentUI);
            }

            foreach (CocktailRecipe recipe in BarInformationManager.Instance.customerOrders.Keys)
            {
                GameObject go = Instantiate(recipeContentUIPrefab.gameObject, customerOrderContainer);
                RecipeContentUi contentUI = go.GetComponent<RecipeContentUi>();
                contentUI.Initialize(recipe, BarInformationManager.Instance.customerOrders[recipe]);
                orderItems.Add(contentUI);
            }

            DrawIngredients();
            DrawOrders();
            ingredientPanel.SetActive(true);

            EventManager.TriggerEvent(new EventManager.OnAnyUIPanelOpened(true));
            isPanelOpen = true;
        }

        public void ClosePanel()
        {
            isPanelOpen = false;
            barCabinet.DeInteract();
            ingredientPanel.SetActive(false);

            foreach (Transform child in ingredientContainer)
            {
                Destroy(child.gameObject);
                ingredientItems.Clear();
            }

            foreach (Transform child in customerOrderContainer)
            {
                Destroy(child.gameObject);
                orderItems.Clear();
            }
            selectedOrderIndex = 0;

            CocktailManager.Instance.ConvertIngredientToActionLog();

            EventManager.TriggerEvent(new EventManager.OnAnyUIPanelOpened(false));
        }

        private void DrawIngredients()
        {
            ingredientItemsCount = ingredientItems.Count;
            int visibleCount = 5;
            int half = visibleCount / 2;

            float angleStep = 30f;

            for (int i = 0; i < ingredientItemsCount; i++)
            {
                GameObject go = ingredientItems[i].gameObject;
                RectTransform rt = go.GetComponent<RectTransform>();

                int relativeIndex = (i - selectedIngredientIndex + ingredientItemsCount) % ingredientItemsCount;
                int circularOffset = relativeIndex <= ingredientItemsCount / 2 ? relativeIndex : relativeIndex - ingredientItemsCount;

                if (Mathf.Abs(circularOffset) > half)
                {
                    go.SetActive(false);
                    continue;
                }

                go.SetActive(true);

                float scale = 1f - Mathf.Abs(circularOffset) * 0.2f;
                rt.localScale = Vector3.one * scale;

                rt.anchoredPosition = new Vector2(0, Mathf.Sin(circularOffset * angleStep * Mathf.Deg2Rad) * ver);

                go.transform.SetSiblingIndex(ingredientItemsCount - Mathf.Abs(circularOffset));
            }

            if (showIngredient)
            {
                mainImage.sprite = ingredientItems[selectedIngredientIndex].ingredient.icon;
                title.text = ingredientItems[selectedIngredientIndex].ingredient.ingredientName;
                description.text = ingredientItems[selectedIngredientIndex].ingredient.description;
            }
        }

        private void DrawOrders()
        {
            orderItemsCount = orderItems.Count;
            int visibleCount = 5;
            int half = visibleCount / 2;

            float angleStep = 30f;

            for (int i = 0; i < orderItemsCount; i++)
            {
                GameObject go = orderItems[i].gameObject;
                RectTransform rt = go.GetComponent<RectTransform>();

                int relativeIndex = (i - selectedOrderIndex + orderItemsCount) % orderItemsCount;
                int circularOffset = relativeIndex <= orderItemsCount / 2 ? relativeIndex : relativeIndex - orderItemsCount;

                if (Mathf.Abs(circularOffset) > half)
                {
                    go.SetActive(false);
                    continue;
                }

                go.SetActive(true);

                float scale = 1f - Mathf.Abs(circularOffset) * 0.2f;
                rt.localScale = Vector3.one * scale;

                rt.anchoredPosition = new Vector2(0, Mathf.Sin(circularOffset * angleStep * Mathf.Deg2Rad) * ver);

                go.transform.SetSiblingIndex(ingredientItemsCount - Mathf.Abs(circularOffset));
            }
            
            if (!showIngredient)
            {
                if (orderItemsCount == 0)
                {
                    showIngredient = true;
                    DrawIngredients();
                    return;
                }
                    
                mainImage.sprite = orderItems[selectedOrderIndex].recipe.icon;
                title.text = orderItems[selectedOrderIndex].recipe.cocktailName;
                description.text = orderItems[selectedOrderIndex].GetRecipeDetails();
            }
        }
    }
}