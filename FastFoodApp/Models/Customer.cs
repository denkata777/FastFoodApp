namespace FastFoodApp.Models
{
    using FastFoodApp.Patterns.Strategy;

    public class Customer
    {
        public string Name { get; set; }
        public int Visits { get; set; }

        public IDiscountStrategy DiscountStrategy { get; set; }

        public Customer(string name, int visits)
        {
            Name = name;
            Visits = visits;
            DiscountStrategy = SetStrategy();
        }

        private IDiscountStrategy SetStrategy()
        {
            if (Visits > 20) return new VipDiscount();
            if (Visits > 10) return new SilverDiscount();
            if (Visits > 5) return new BronzeDiscount();

            return new NoDiscount();
        }
    }
}