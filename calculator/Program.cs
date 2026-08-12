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
            else
            {
                Console.WriteLine($"You selected option {choice}.");
            }

        }
    }
}