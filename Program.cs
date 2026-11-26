namespace ATM_System
{
    internal class Program
    {
        static void Main()
            {
                double balance = 10000000; // starting balance
                char choice = ' ';

                // 5. Repeat Menu (While Loop)
                while (choice != 'D')
                {
                    // 1. Main Menu
                    Console.WriteLine("\n===== Welcome to Simple ATM =====");
                    Console.WriteLine("A. Check Balance");
                    Console.WriteLine("B. Deposit");
                    Console.WriteLine("C. Withdraw");
                    Console.WriteLine("D. Exit");
                    Console.Write("Choose an option: ");

                    string input = Console.ReadLine ();
                    choice = string.IsNullOrEmpty(input) ? ' ' : char.ToUpper(input[0]);

                    switch (choice)
                    {
                        case 'A': // 2. Check Balance
                            Console.WriteLine("Current balance: " + balance);
                            if (balance > 0)
                                Console.WriteLine("Active");
                            else
                                Console.WriteLine("Zero");
                            break;

                        case 'B': // 3. Deposit
                            Console.Write("Enter deposit amount: ");
                            double.TryParse(Console.ReadLine(), out double deposit);
                            if (deposit > 0)
                            {
                                balance += deposit;
                                Console.WriteLine("Deposit is Done.");
                            }
                            else
                            {
                                Console.WriteLine("Invalid Amount");
                            }
                            break;

                        case 'C': // 4. Withdraw (Nested If)
                            Console.Write("Enter withdraw amount: ");
                            double.TryParse(Console.ReadLine(), out double withdraw);
                            if (withdraw > 0)
                            {
                                if (withdraw > balance)
                                {
                                    Console.WriteLine("Insufficient Balance");
                                }
                                else
                                {
                                    balance -= withdraw;
                                    Console.WriteLine("DONE");
                                }
                            }
                            else
                            {
                                Console.WriteLine("operation rejected");
                            }
                            break;

                        case 'D':
                            Console.WriteLine("SEE YOU");
                            break;

                        default:
                            Console.WriteLine("Invalid option, try again later.");
                            break;
                    }
                }
            }
        }

    }
 







       


