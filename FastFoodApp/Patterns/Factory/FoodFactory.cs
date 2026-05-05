using System;
using FastFoodApp.Models.Food;

namespace FastFoodApp.Patterns.Factory
{
    public static class FoodFactory
    {
        public static IFood CreateFood(string type)
        {
            return type.ToLower() switch
            {
                "burger" => new Burger(),
                "pizza" => new Pizza(),
                "drink" => new Drink(),
                _ => throw new ArgumentException("Invalid food type!")
            };
        }
    }
}