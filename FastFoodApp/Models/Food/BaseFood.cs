using System;

namespace FastFoodApp.Models.Food
{
    public abstract class BaseFood : IFood
    {
        public string Name { get; protected set; }
        public double Price { get; protected set; }
        public int PreparationTime { get; protected set; }
        public string Description { get; protected set; }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"{Name} - {Price:F2} lv");
            Console.WriteLine($"Time: {PreparationTime} min");
            Console.WriteLine($"Description: {Description}");
        }
    }
}