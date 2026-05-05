namespace FastFoodApp.Models.Food
{
    public interface IFood
    {
        string Name { get; }
        double Price { get; }
        int PreparationTime { get; }
        string Description { get; }

        void PrintInfo();
    }
}