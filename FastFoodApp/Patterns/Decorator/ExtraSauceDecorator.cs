using FastFoodApp.Models.Food;

namespace FastFoodApp.Patterns.Decorator
{
    public class ExtraSauceDecorator : FoodDecorator
    {
        public ExtraSauceDecorator(IFood food) : base(food) { }

        public override string Name => food.Name + " + Sauce";
        public override double Price => food.Price + 0.80;
        public override string Description => food.Description + ", extra sauce";
    }
}