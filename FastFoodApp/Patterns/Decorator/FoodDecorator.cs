using FastFoodApp.Models.Food;

namespace FastFoodApp.Patterns.Decorator
{
    public abstract class FoodDecorator : IFood
    {
        protected IFood food;

        protected FoodDecorator(IFood food)
        {
            this.food = food;
        }

        public virtual string Name => food.Name;
        public virtual double Price => food.Price;
        public virtual int PreparationTime => food.PreparationTime;
        public virtual string Description => food.Description;

        public virtual void PrintInfo()
        {
            food.PrintInfo();
        }
    }
}