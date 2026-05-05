namespace FastFoodApp.Patterns.Strategy
{
    public class SilverDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price) => price * 0.90;

        public string GetDiscountInfo() => "Silver (10%)";
    }
}