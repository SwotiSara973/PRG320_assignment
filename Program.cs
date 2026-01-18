using System;

class Program
{
    // Stores account balance (static so all methods can use it)
    static double balance = 0.0;

    // Hardcoded PIN for login
    static string correctPin = "1234";

    static void Main(string[] args)
    {
        // -------- LOGIN SYSTEM --------
        int attempts = 0;
        bool loggedIn = false;

        // Allow only 3 attempts to enter PIN
        while (attempts < 3 && !loggedIn)
        {
            Console.Write("Enter PIN: ");
            string enteredPin = Console.ReadLine();

            if (enteredPin == correctPin)
            {
                loggedIn = true;
                Console.WriteLine("Login successful!");
            }
            else
            {
                attempts++;
                Console.WriteLine($"Incorrect PIN. Attempts remaining: {3 - attempts}");
            }
        }

        // If login fails after 3 attempts, lock system
        if (!loggedIn)
        {
            Console.WriteLine("Too many failed attempts. System locked.");
            return; // Stops the program
        }

        // -------- MAIN BANKING MENU --------
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n--- Simple Banking System ---");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Balance Inquiry");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            // Switch statement to handle user choice
            switch (choice)
            {
                case "1":
                    Deposit();
                    break;

                case "2":
                    Withdraw();
                    break;

                case "3":
                    CheckBalance();
                    break;

                case "4":
                    exit = true;
                    Console.WriteLine("Thank you for using the banking system.");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    // -------- DEPOSIT FUNCTION --------
    static void Deposit()
    {
        Console.Write("Enter amount to deposit: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        // Check if amount is positive
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Deposit successful. New balance: {balance}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be positive.");
        }
    }

    // -------- WITHDRAW FUNCTION --------
    static void Withdraw()
    {
        Console.Write("Enter amount to withdraw: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        // Check if amount is positive
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive.");
        }
        // Prevent withdrawing more than balance
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else
        {
            balance -= amount;
            Console.WriteLine($"Withdrawal successful. Remaining balance: {balance}");
        }
    }

    // -------- BALANCE INQUIRY FUNCTION --------
    static void CheckBalance()
    {
        Console.WriteLine($"Current balance: {balance}");
    }
}
