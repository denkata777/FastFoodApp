using System;

namespace FastFoodApp.Core
{
    public class Engine
    {
        private CommandHandler commandHandler;

        public Engine()
        {
            commandHandler = new CommandHandler();
        }

        public void Run()
        {
            Console.WriteLine("=== FAST FOOD SYSTEM ===");

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\nEnter command:");
                string input = Console.ReadLine();

                try
                {
                    isRunning = commandHandler.Handle(input);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            Console.WriteLine("System stopped.");
        }
    }
}