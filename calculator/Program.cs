using System;
using System.Collections;
using System.Collections.Generic; // Required for List

namespace ConsoleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            int calculationCount = 0; //calc counter
            List<string> history = new List<string>(); //history list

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
                Console.WriteLine("8. Percentage");
                Console.WriteLine("9. View History");
                Console.WriteLine("10. Exit");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine() ?? "";

                string operationName = choice switch
                {
                    "1" => "Addition",
                    "2" => "Subtraction",
                    "3" => "Multiplication",
                    "4" => "Division",
                    "5" => "Modulus",
                    "6" => "Power",
                    "7" => "Square Root",
                    "8" => "Percentage",
                    "9" => "Calculation History",
                    "10" => "Exit",
                    _ => "Unknown"
                };

                //choice validation
                if (choice == "1" || choice == "2" || choice == "3" || choice == "4" || choice == "5" || choice == "6" || choice == "7" || choice == "8")
                {
                    Console.WriteLine($"\n--- Starting {operationName} ---"); //shows operation

                    double num1;
                    double num2 = 0; //0 for sqrt

                    while (true)
                    {
                        Console.Write("Enter first number: ");
                        if (double.TryParse(Console.ReadLine(), out num1)) break;
                        Console.WriteLine("Invalid number. Try again.");
                    }

                    //skip if sqrt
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

                    //final eq string
                    string result = "";

                    //math function
                    switch (choice)
                    {
                        case "1":
                            result = $"{num1} + {num2} = {num1 + num2}";
                            break;
                        case "2":
                            result = $"{num1} - {num2} = {num1 - num2}";
                            break;
                        case "3":
                            result = $"{num1} * {num2} = {num1 * num2}";
                            break;
                        case "4":
                            if (num2 == 0)
                            {
                                Console.WriteLine("Error. Cannot divide by zero.");
                            }
                            else
                            {
                                result = $"{num1} / {num2} = {num1 / num2}";
                            }
                            break;
                        case "5":
                            if (num2 == 0)
                            {
                                Console.WriteLine("Error. Cannot perform modulus by zero");
                            }
                            else
                            {
                                result = $"{num1} % {num2} = {num1 % num2}";
                            }
                            break;
                        case "6":
                            result = $"{num1} ^ {num2} = {Math.Pow(num1, num2)}";
                            break;
                        case "7":
                            result = $"√{num1} = {Math.Sqrt(num1)}";
                            break;
                        case "8":
                            result = $"{num1}% of {num2} = {(num1 / 100) * num2}";
                            break;
                    }

                    //if successful add to history
                    if (result != "")
                    {
                        Console.WriteLine(result);
                        history.Add(result);
                        calculationCount++;
                    }
                }
                else if (choice == "9") //history
                {
                    Console.WriteLine($"\n--- {operationName} ---"); // shows operation

                    if (history.Count == 0)
                    {
                        Console.WriteLine("No calculations in history yet.");
                    }
                    else
                    {
                        foreach (string calculation in history)
                        {
                            Console.WriteLine(calculation);
                        }
                    }
                }
                //exit
                else if (choice == "10")
                {
                    Console.WriteLine($"You have completed {calculationCount} calculations!");
                    Console.WriteLine("Exiting calculator...");
                    return;
                }
                //invalid entry handling
                else
                {
                    Console.WriteLine("Invalid selection. Please choose a valid option (1-10).");
                }
            }
        }
    }
}