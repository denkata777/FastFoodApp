namespace FastFoodApp.Patterns.Strategy
{
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double price);
        string GetDiscountInfo();
    }
}