using System;

namespace FastFoodApp.Patterns.Builder
{
    public class ReceiptBuilder
    {
        private Receipt receipt = new Receipt();

        public ReceiptBuilder AddHeader(string header)
        {
            receipt.Header = header;
            return this;
        }

        public ReceiptBuilder AddItem(string item)
        {
            receipt.Items.Add(item);
            return this;
        }

        public ReceiptBuilder SetSubtotal(double subtotal)
        {
            receipt.Subtotal = subtotal;
            return this;
        }

        public ReceiptBuilder SetTotal(double total)
        {
            receipt.Total = total;
            return this;
        }

        public ReceiptBuilder SetPayment(double paid)
        {
            receipt.Paid = paid;
            receipt.Change = paid - receipt.Total;
            return this;
        }

        public ReceiptBuilder AddFooter(string footer)
        {
            receipt.Footer = footer;
            return this;
        }

        public Receipt Build()
        {
            return receipt;
        }

        public void Print()
        {
            Console.WriteLine("\n=== RECEIPT ===");
            Console.WriteLine(receipt.Header);

            foreach (var item in receipt.Items)
                Console.WriteLine(item);

            Console.WriteLine($"Subtotal: {receipt.Subtotal:F2} euro");
            Console.WriteLine($"Total: {receipt.Total:F2} euro");
            Console.WriteLine($"Paid: {receipt.Paid:F2} euro");
            Console.WriteLine($"Change: {receipt.Change:F2} euro");

            Console.WriteLine(receipt.Footer);
        }
    }
}