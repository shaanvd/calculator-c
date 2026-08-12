using System;

namespace calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("================================");
            Console.WriteLine(" C# CONSOLE CALCULATOR");
            Console.WriteLine("================================");
            Console.WriteLine("");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("5. Modulus");
            Console.WriteLine("6. Exit");
            Console.WriteLine("");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine() ?? "";

            if (choice != "1" && choice != "2" && choice != "3" && choice != "4" && choice != "5" && choice != "6")
            {
                Console.WriteLine("Invalid selection. Please choose a valid option (1-6).");
            }
            else if (choice == "6")
            {
                Console.WriteLine("Exiting calculator...");
            }
            else
            {
                double num1;
                double num2;

                Console.Write("Enter first number: ");
                while (!double.TryParse(Console.ReadLine(), out num1))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    Console.Write("Enter first number: ");
                }
                Console.Write("Enter second number: ");
                while (!double.TryParse(Console.ReadLine(), out num2))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    Console.Write("Enter second number: ");
                }
                Console.WriteLine($"Numbers accepted: {num1} and {num2}");
            }

        }
    }
}