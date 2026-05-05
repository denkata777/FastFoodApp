using System;
using System.Collections.Generic;
using FastFoodApp.Models;
using FastFoodApp.Models.Food;
using FastFoodApp.Patterns.Factory;
using FastFoodApp.Patterns.Decorator;
using FastFoodApp.Patterns.Observer;
using FastFoodApp.Services;

namespace FastFoodApp.Core
{
    public class CommandHandler : ISubject
    {
        private List<IObserver> observers = new();

        private StatisticsService statisticsService;
        private FileService fileService;

        public CommandHandler()
        {
            statisticsService = new StatisticsService();
            fileService = new FileService();

            Register(statisticsService);
        }

        public bool Handle(string input)
        {
            switch (input?.ToLower())
            {
                case "menu":
                    ShowMenu();
                    break;

                case "order":
                    CreateOrder();
                    break;

                case "report":
                    statisticsService.PrintDailyReport();
                    break;

                case "save":
                    SaveReport();
                    break;

                case "help":
                    ShowHelp();
                    break;

                case "exit":
                    return false;

                default:
                    Console.WriteLine("Unknown command. Type 'help'");
                    break;
            }

            return true;
        }
        private void ShowMenu()
        {
            MenuService menuService = new MenuService();
            var menu = menuService.CreateDailyMenu();

            Console.WriteLine("\n=== DAILY MENU ===\n");
            menu.Show();
        }

        private void CreateOrder()
        {
            Order order = new Order();

            Console.Write("Customer name: ");
            string name = Console.ReadLine();

            Console.Write("Visits: ");
            int visits = int.Parse(Console.ReadLine());

            Customer customer = new Customer(name, visits);

            while (true)
            {
                Console.Write("Add food (burger/pizza/drink) or 'done': ");
                string type = Console.ReadLine();

                if (type == "done")
                    break;

                try
                {
                    IFood food = FoodFactory.CreateFood(type);

                    Console.Write("Extras (cheese/bacon/sauce/none): ");
                    string extra = Console.ReadLine();

                    switch (extra?.ToLower())
                    {
                        case "cheese":
                            food = new CheeseDecorator(food);
                            break;
                        case "bacon":
                            food = new BaconDecorator(food);
                            break;
                        case "sauce":
                            food = new ExtraSauceDecorator(food);
                            break;
                    }

                    order.Items.Add(food);
                }
                catch
                {
                    Console.WriteLine("Invalid food type!");
                }
            }

            Console.Write("Delivery (yes/no): ");
            order.IsDelivery = Console.ReadLine().ToLower() == "yes";

            double subtotal = order.GetTotal();
            double total = customer.DiscountStrategy.ApplyDiscount(subtotal);

            Console.Write("Paid amount: ");
            double paid = double.Parse(Console.ReadLine());

            Console.WriteLine("\n===== RECEIPT =====");
            Console.WriteLine($"Customer: {customer.Name}");
            Console.WriteLine($"Visits: {customer.Visits}");
            Console.WriteLine($"Discount: {customer.DiscountStrategy.GetDiscountInfo()}");

            foreach (var item in order.Items)
            {
                Console.WriteLine($"- {item.Name} - {item.Price:F2} lv");
            }

            Console.WriteLine($"Subtotal: {subtotal:F2} lv");
            Console.WriteLine($"Total: {total:F2} lv");
            Console.WriteLine($"Paid: {paid:F2} lv");
            Console.WriteLine($"Change: {paid - total:F2} lv");

            Notify(order);
        }

        private void SaveReport()
        {
            string report = statisticsService.GenerateReportText();
            fileService.SaveReport(report, "daily-report");

            Console.WriteLine("Report saved successfully!");
        }

        private void ShowHelp()
        {
            Console.WriteLine("\nCommands:");
            Console.WriteLine("menu   - show daily menu");
            Console.WriteLine("order  - create order");
            Console.WriteLine("report - show statistics");
            Console.WriteLine("save   - save report to file");
            Console.WriteLine("exit   - exit system");
        }

        public void Register(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Notify(Order order)
        {
            foreach (var obs in observers)
            {
                obs.Update(order);
            }
        }
    }
}