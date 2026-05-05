using FastFoodApp.Models;

namespace FastFoodApp.Patterns.Observer
{
    public interface IObserver
    {
        void Update(Order order);
    }
}