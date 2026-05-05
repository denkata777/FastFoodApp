using FastFoodApp.Models.Food;

namespace FastFoodApp.Patterns.Decorator
{
    public class BaconDecorator : FoodDecorator
    {
        public BaconDecorator(IFood food) : base(food) { }

        public override string Name => food.Name + " + Bacon";
        public override double Price => food.Price + 1.80;
        public override string Description => food.Description + ", bacon";
    }
}