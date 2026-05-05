using System;
using System.Collections.Generic;

namespace FastFoodApp.Patterns.Composite
{
    public class MenuCategory : MenuComponent
    {
        private string name;
        private List<MenuComponent> items = new();

        public MenuCategory(string name)
        {
            this.name = name;
        }

        public void Add(MenuComponent component)
        {
            items.Add(component);
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}[{name}]");

            foreach (var item in items)
            {
                item.Display(indent + 2);
            }
        }
    }
}