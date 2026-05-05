namespace FastFoodApp.Models.Food
{
    public class Burger : BaseFood
    {
        public Burger()
        {
            Name = "Burger";
            Price = 5.50;
            PreparationTime = 10;
            Description = "Beef, bread, lettuce, tomato";
        }
    }
}