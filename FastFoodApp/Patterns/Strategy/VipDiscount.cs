namespace FastFoodApp.Patterns.Strategy
{
    public class VipDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price) => price * 0.80;

        public string GetDiscountInfo() => "VIP (20%)";
    }
}