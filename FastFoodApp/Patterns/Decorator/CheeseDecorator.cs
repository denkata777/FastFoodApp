using FastFoodApp.Models.Food;

namespace FastFoodApp.Patterns.Decorator
{
    public class CheeseDecorator : FoodDecorator
    {
        public CheeseDecorator(IFood food) : base(food) { }

        public override string Name => food.Name + " + Cheese";
        public override double Price => food.Price + 1.20;
        public override string Description => food.Description + ", cheese";
    }
}