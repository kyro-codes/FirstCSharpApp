using System;

class ATM
{
    static void Main()
    {
        double balance = 1000; // Starting balance
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("===== ATM MENU =====");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter amount to deposit: ");
                    double deposit = Convert.ToDouble(Console.ReadLine());

                    if (deposit > 0)
                    {
                        balance += deposit;
                        Console.WriteLine($"₦{deposit} deposited successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount.");
                    }
                    break;

                case "2":
                    Console.Write("Enter amount to withdraw: ");
                    double withdraw = Convert.ToDouble(Console.ReadLine());

                    if (withdraw <= 0)
                    {
                        Console.WriteLine("Invalid amount.");
                    }
                    else if (withdraw > balance)
                    {
                        Console.WriteLine("Insufficient funds.");
                    }
                    else
                    {
                        balance -= withdraw;
                        Console.WriteLine($"₦{withdraw} withdrawn successfully.");
                    }
                    break;

                case "3":
                    Console.WriteLine($"Current Balance: ₦{balance}");
                    break;

                case "4":
                    Console.WriteLine("Thank you for using our ATM.");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }
}