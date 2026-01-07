using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankApp.Model
{
    public class AddCustomerService
    {
        private Dictionary<double, Customer> customers;//implement  the dictionary as customers

        public AddCustomerService(Dictionary<double, Customer> customers)//adding the customer fromthe customer
        {
            this.customers = customers;
        }
        //exexute automatically when the user called
        public void Execute()
        {
            Customer customer = new Customer();
            AccountGenerator generator = new AccountGenerator();
            // Auto-generate account number and ATM pin
            customer.AccountNo = generator.GenerateAccountNo();
            customer.AtmPin = generator.GeneratePin();

            // Customer Name
            Console.Write("Enter Customer Name: ");//input from the user
            customer.Name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(customer.Name) )//check the uinput wheather  it is null or not
            {
                Console.WriteLine("Invalid Name");
                return;
            }

            // Account Type as savings/current
            Console.Write("Enter Account Type (Savings/Current): ");
            customer.AccountType = Console.ReadLine();

            // Balance
            Console.Write("Enter Balance: ");
            decimal balance;
            if (!decimal.TryParse(Console.ReadLine(), out balance))//check if the balance in other types rather than numeric
            {
                Console.WriteLine("Balance must be numeric");
                return;
            }
            customer.Balance = balance;

            // Minimum Balance
            Console.Write("Enter Minimum Balance: ");
            decimal minBalance;
            if (!decimal.TryParse(Console.ReadLine(), out minBalance))//check wheather th balance is not in integers
            {
                Console.WriteLine("Minimum Balance must be numeric");
                return;
            }
            customer.MinBalance = minBalance;

            // Mobile Number
            Console.Write("Enter Mobile Number 10 digits: ");
            customer.Mobile = Console.ReadLine();
            if (customer.Mobile.Length != 10 )//check the th mobile number size
            {
                Console.WriteLine("Invalid Mobile Number");
                return;
            }

            // Email
            Console.Write("Enter Email Id: ");
            customer.Email = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(customer.Email))//check wheather the given email have any spaces o not
            {
                Console.WriteLine("Invalid Email");
                return;
            }
            customer.IsActive = true;//set account active default
            // Add to dictionary
            customers.Add(customer.AccountNo, customer);

            Console.WriteLine("\nCustomer Added Successfully!");
            Console.WriteLine($"Account No: {customer.AccountNo}");
            Console.WriteLine($"ATM PIN:{customer.AtmPin}");
        }
    }
}