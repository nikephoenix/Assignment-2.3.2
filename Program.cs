// See https://aka.ms/new-console-template for more information

// Design a tip calculator : enter the bill total, tip % and display grand total after adding tip.

// Use the format specifiers to display currency, % symbol.

using System;

class Program {
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Tip Calculator!");

        // Get the bill total from the user

        Console.Write("Enter the bill total: ");
        string billInput = Console.ReadLine();
        if (!decimal.TryParse(billInput, out decimal billTotal) || billTotal < 0)
        {
            Console.WriteLine("Invalid bill total. Please enter a positive number.");
            return;
        }
        // Get the tip percentage from the user

        Console.Write("Enter the tip percentage (e.g., 15 for 15%): ");
        string tipInput = Console.ReadLine();
        if (!decimal.TryParse(tipInput, out decimal tipPercentage) || tipPercentage < 0)
        {
            Console.WriteLine("Invalid input. Please enter a positive number.");
            return;
        }
        // Calculate the tip amount and grand total

        decimal tipAmount = billTotal * (tipPercentage / 100);
        decimal grandTotal = billTotal + tipAmount;

        // Display the results with appropriate formatting

        Console.WriteLine($"\nBill Total: {billTotal:C}");
        Console.WriteLine($"Tip Percentage: {tipPercentage}%");
        Console.WriteLine($"Tip Amount: {tipAmount:C}");
        Console.WriteLine($"Grand Total: {grandTotal:C}");
    }
}
