# C# Console Calculator

A command-line calculator built in C#. This application was developed step-by-step using Git branches and focuses on handling user input safely so the program does not crash.

## Features

The calculator supports the following operations and safely handles invalid inputs:

*   **Basic Math:** Addition, Subtraction, Multiplication, Division, and Modulus. (Includes protection against dividing by zero).
*   **Advanced Math:** Power, Square Root, and Percentage.
*   **History:** Saves and displays past calculations from your current session.
*   **Counter:** Tracks the total number of calculations you complete before exiting.

## Technical Details

*   **Input Validation:** Uses loops and `double.TryParse()` to prevent errors if a user types letters instead of numbers.
*   **Error Handling:** Checks for zero values before running Division or Modulus operations.
*   **C# Features:** Uses modern switch expressions to clean up the code and a `List<string>` to store the history.
