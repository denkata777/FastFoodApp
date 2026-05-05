using System;

namespace FastFoodApp.Patterns.TemplateMethod
{
    public class RestaurantDay : WorkDay
    {
        protected override void MorningPreparation()
        {
            Console.WriteLine("Morning: Preparing ingredients and menu...");
        }

        protected override void LunchService()
        {
            Console.WriteLine("Lunch: Serving customers...");
        }

        protected override void EveningReport()
        {
            Console.WriteLine("Evening: Closing day and preparing report...");
        }
    }
}