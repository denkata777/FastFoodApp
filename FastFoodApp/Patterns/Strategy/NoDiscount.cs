namespace FastFoodApp.Patterns.Strategy
{
    public class NoDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price) => price;

        public string GetDiscountInfo() => "No discount";
    }
}