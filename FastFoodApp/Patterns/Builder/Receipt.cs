using System.Collections.Generic;

namespace FastFoodApp.Patterns.Builder
{
    public class Receipt
    {
        public string Header { get; set; }
        public List<string> Items { get; set; } = new();
        public double Subtotal { get; set; }
        public double Total { get; set; }
        public double Paid { get; set; }
        public double Change { get; set; }
        public string Footer { get; set; }
    }
}