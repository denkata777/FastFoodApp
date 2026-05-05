using FastFoodApp.Patterns.Composite;

namespace FastFoodApp.Models
{
    public class Menu
    {
        public MenuComponent Root { get; set; }

        public void Show()
        {
            Root.Display();
        }
    }
}