namespace FastFoodApp.Models.Food
{
    public class Pizza : BaseFood
    {
        public Pizza()
        {
            Name = "Pizza";
            Price = 8.00;
            PreparationTime = 15;
            Description = "Cheese, tomato sauce, dough";
        }
    }
}