using System;

namespace ConsoleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            //Menu
            Console.WriteLine("================================");
            Console.WriteLine(" C# CONSOLE CALCULATOR");
            while (true)
            {
                Console.WriteLine("================================");
                Console.WriteLine("1. Addition");
                Console.WriteLine("2. Subtraction");
                Console.WriteLine("3. Multiplication");
                Console.WriteLine("4. Division");
                Console.WriteLine("5. Modulus");
                Console.WriteLine("6. Power");
                Console.WriteLine("7. Square Root");
                Console.WriteLine("8. Exit");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine() ?? "";

                //choice validation
                if (choice == "1" || choice == "2" || choice == "3" || choice == "4" || choice == "5" || choice == "6" || choice == "7")
                {
                    double num1;
                    double num2 = 0; //0 for sqrt

                    while (true)
                    {
                        Console.Write("Enter first number: ");
                        if (double.TryParse(Console.ReadLine(), out num1)) break;
                        Console.WriteLine("Invalid number. Try again.");
                    }

                    if (choice != "7")
                    {
                        while (true)
                        {
                            Console.Write("Enter second number: ");
                            if (double.TryParse(Console.ReadLine(), out num2)) break;
                            Console.WriteLine("Invalid number. Try again.");
                        }
                    }

                    Console.WriteLine("================================");
                    //math function
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
                            break;
                        case "2":
                            Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
                            break;
                        case "3":
                            Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
                            break;
                        case "4":
                            if (num2 == 0)
                            {
                                Console.WriteLine("Error. Cannot divide by zero.");
                            }
                            else
                            {
                                Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
                            }
                            break;
                        case "5":
                            if (num2 == 0)
                            {
                                Console.WriteLine("Error. Cannot perform modulus by zero");
                            }
                            else
                            {
                                Console.WriteLine($"{num1} % {num2} = {num1 % num2}");
                            }
                            break;
                        case "6":
                            Console.WriteLine($"{num1} ^ {num2} = {Math.Pow(num1, num2)}");
                            break;
                        case "7":
                            Console.WriteLine($"√{num1} = {Math.Sqrt(num1)}");
                            break;

                    }
                }
                //exit
                else if (choice == "8")
                {
                    Console.WriteLine("Exiting calculator...");
                    return;
                }
                //invalid entry handling
                else
                {
                    Console.WriteLine("Invalid selection. Please choose a valid option (1-6).");
                }
            }
        }
    }
}