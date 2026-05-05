namespace FastFoodApp.Patterns.Observer
{
    public interface ISubject
    {
        void Register(IObserver observer);
        void Notify(Models.Order order);
    }
}