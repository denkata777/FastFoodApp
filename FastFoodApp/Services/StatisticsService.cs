using System;
using System.Collections.Generic;
using System.Linq;
using FastFoodApp.Models;
using FastFoodApp.Models.Food;
using FastFoodApp.Patterns.Observer;

namespace FastFoodApp.Services
{
    public class StatisticsService : IObserver
    {
        private List<Order> orders = new();

        // Observer update
        public void Update(Order order)
        {
            orders.Add(order);
        }

        // 📊 Генериране на текстов отчет (за конзола + файл)
        public string GenerateReportText()
        {
            if (orders.Count == 0)
                return "No orders for today.";

            double totalRevenue = orders.Sum(o => o.GetTotal());
            int totalOrders = orders.Count;

            var topFoods = orders
                .SelectMany(o => o.Items)
                .GroupBy(f => f.Name)
                .OrderByDescending(g => g.Count())
                .Take(5);

            string report = "=== DAILY REPORT ===\n\n";
            report += $"Total Orders: {totalOrders}\n";
            report += $"Total Revenue: {totalRevenue:F2} lv\n\n";

            report += "Top Foods:\n";

            foreach (var food in topFoods)
            {
                report += $"- {food.Key}: {food.Count()} orders\n";
            }

            return report;
        }
        public void PrintDailyReport()
        {
            Console.WriteLine(GenerateReportText());
        }
    }
}