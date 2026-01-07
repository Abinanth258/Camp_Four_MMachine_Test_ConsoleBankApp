using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankApp.Model
{
    public class AccountStatusService
    {
        private Dictionary<double, Customer> customers;

        public AccountStatusService(Dictionary<double, Customer> customers)
        {
            this.customers = customers;
        }

        public void Execute()
        {
            Console.Write("Enter Account Number: ");
            if (!double.TryParse(Console.ReadLine(), out double accNo))
            {
                Console.WriteLine("Invalid Account Number");
                return;
            }

            if (!customers.ContainsKey(accNo))
            {
                Console.WriteLine("Account not found");
                return;
            }

            Customer customer = customers[accNo];

            Console.WriteLine($"Current Status: {(customer.IsActive ? "Active" : "Inactive")}");
            Console.WriteLine("1. Activate Account");
            Console.WriteLine("2. Deactivate Account");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                customer.IsActive = true;
                Console.WriteLine("Account Activated Successfully");
            }
            else if (choice == "2")
            {
                customer.IsActive = false;
                Console.WriteLine("Account Deactivated Successfully");
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }
        }
    }
}
