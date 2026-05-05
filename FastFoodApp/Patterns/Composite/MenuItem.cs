using System;
using FastFoodApp.Models.Food;

namespace FastFoodApp.Patterns.Composite
{
    public class MenuItem : MenuComponent
    {
        private IFood food;

        public MenuItem(IFood food)
        {
            this.food = food;
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}- {food.Name} ({food.Price:F2} euro)");
        }
    }
}