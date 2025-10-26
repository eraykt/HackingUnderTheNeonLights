using System.Collections.Generic;
using HUL.Bar;
using UnityEngine;

namespace HUL.Information
{
    public class BarInformationManager : Manager<BarInformationManager>
    {
        public int currentLevel;
        
        [SerializeField] 
        private List<DrinkData> drinkData;
        
        private DrinkData cachedDrinkData;
        
        private int cachedLevelIndex = -1;
        
        [SerializeField]
        private List<CustomerSpawnerData> customerDataList;
        
        public Dictionary<CocktailRecipe, int> customerOrders { get; private set; } = new Dictionary<CocktailRecipe, int>();
        
        public DrinkData GetCurrentLevelData()
        {
            if (cachedLevelIndex != currentLevel)
            {
                cachedDrinkData = new DrinkData();

                for (int i = 0; i < currentLevel + 1; i++)
                {
                    cachedDrinkData.ingredients.AddRange(drinkData[i].ingredients);
                    cachedDrinkData.cocktails.AddRange(drinkData[i].cocktails);
                }
                
                cachedLevelIndex = currentLevel;
            }
            
            return cachedDrinkData;
        }

        public List<CustomerData> GetCurrentCustomerSpawnData()
        {
            List<CustomerData> unorderedCustomers = new List<CustomerData>();
            List<(int order, CustomerData data)> orderedCustomers = new List<(int order, CustomerData data)>();

            foreach (CustomerSpawnerData.Customers data in customerDataList[currentLevel].customerLevelData)
            {
                Debug.Assert(data.amount > 0, "Customer amount must be greater than 0");

                for (int i = 0; i < data.amount; i++)
                {
                    if (data.order != -1)
                    {
                        orderedCustomers.Add((data.order, data.customerData));
                    }
                    else
                    {
                        unorderedCustomers.Add(data.customerData);
                    }
                }
            }

            unorderedCustomers.ShuffleList();
        
            orderedCustomers.Sort((a, b) => a.order.CompareTo(b.order));

            foreach (var ordered in orderedCustomers)
            {
                Debug.Assert(ordered.order >= 0 && ordered.order <= unorderedCustomers.Count, "Invalid order index");
                unorderedCustomers.Insert(ordered.order, ordered.data);
            }

            return unorderedCustomers;
        }
        
        public void AddCustomerOrder(CocktailRecipe recipe)
        {
            if (!customerOrders.TryAdd(recipe, 1))
            {
                customerOrders[recipe]++;
            }
        }
        
        public void RemoveCustomerOrder(CocktailRecipe recipe)
        {
            if (customerOrders.ContainsKey(recipe))
            {
                customerOrders[recipe]--;
                if (customerOrders[recipe] <= 0)
                {
                    customerOrders.Remove(recipe);
                }
            }
        }
        
        [System.Serializable]
        public class DrinkData
        {
            public List<Ingredient> ingredients;
            public List<CocktailRecipe> cocktails;
            
            public DrinkData()
            {
                ingredients = new List<Ingredient>();
                cocktails = new List<CocktailRecipe>();
            }
        }

        [System.Serializable]
        public class CustomerSpawnerData
        {
            public List<Customers> customerLevelData;
            
            [System.Serializable]
            public class Customers
            {
                public CustomerData customerData;
                public int amount = 1;
                public int order = -1;
            }
        }
    }
}