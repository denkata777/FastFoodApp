using System.Collections.Generic;
using System.Linq;
using FastFoodApp.Models.Food;

namespace FastFoodApp.Models
{
    public class Order
    {
        public List<IFood> Items { get; set; } = new();
        public bool IsDelivery { get; set; }

        public double DeliveryFee => IsDelivery ? 3.50 : 0;

        public double GetTotal()
        {
            return Items.Sum(x => x.Price) + DeliveryFee;
        }
    }
}