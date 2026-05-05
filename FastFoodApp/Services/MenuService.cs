using FastFoodApp.Models;
using FastFoodApp.Models.Food;
using FastFoodApp.Patterns.Composite;

namespace FastFoodApp.Services
{
    public class MenuService
    {
        public Menu CreateDailyMenu()
        {
            var main = new MenuCategory("Main Dishes");
            main.Add(new MenuItem(new Burger()));
            main.Add(new MenuItem(new Pizza()));

            var drinks = new MenuCategory("Drinks");
            drinks.Add(new MenuItem(new Drink()));

            var root = new MenuCategory("DAILY MENU");
            root.Add(main);
            root.Add(drinks);

            return new Menu { Root = root };
        }
    }
}