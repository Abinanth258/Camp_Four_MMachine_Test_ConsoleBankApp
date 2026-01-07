using ConsoleBankApp.Model;
using ConsoleBankApp.Model.Services;

namespace ConsoleBankApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Dictionary to store all customers
            Dictionary<double, Customer> customers = new Dictionary<double, Customer>();
            //menu driven for atm app
            while (true)
            {
                Console.WriteLine("\n ATM APP MENU");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Update Customer Details");
                Console.WriteLine("3. Display All Customers");
                Console.WriteLine("4. Deposit Money");
                Console.WriteLine("5. Withdraw Money");
                Console.WriteLine("6. Exit");

                Console.Write("Enter your choice: ");//input from the user
                string input = Console.ReadLine();
                int choice;
                if (!int.TryParse(input, out choice))//it exceeds 
                {
                    Console.WriteLine("Invalid input");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        new AddCustomerService(customers).Execute();
                        break;
                    case 2:
                        new UpdateCustomerService(customers).Execute();
                        break;
                    case 3:
                        new DisplayCustomerService(customers).Execute();
                        break;
                    case 4:
                        new DepositService(customers).Execute();
                        break;
                    case 5:
                        new WithdrawalService(customers).Execute();
                        break;
                    case 6:
                        Console.WriteLine("Thank you!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice, enter a number between ");
                        break;
                }
            }
        }
    }
}