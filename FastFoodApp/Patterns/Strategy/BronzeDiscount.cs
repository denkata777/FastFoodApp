namespace FastFoodApp.Patterns.Strategy
{
    public class BronzeDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price) => price * 0.95;

        public string GetDiscountInfo() => "Bronze (5%)";
    }
}