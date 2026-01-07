using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankApp.Model
{
    public class WithdrawalService
    {
        private Dictionary<double, Customer> customers;

        public WithdrawalService(Dictionary<double, Customer> customers)
        {
            this.customers = customers;
        }

        public void Execute()
        {
            Console.Write("Enter Account Number: ");
            double accNo;
            if (!double.TryParse(Console.ReadLine(), out accNo))
            {
                Console.WriteLine("Invalid Account Number");
                return;
            }

            if (!customers.ContainsKey(accNo))
            {
                Console.WriteLine("Account number not found..!!!");
                return;
            }

            Customer customer = customers[accNo];
            if (!customer.IsActive)
            {
                Console.WriteLine("Account is inactive. Withdrawal not allowed.");
                return;
            }

            Console.Write("Enter Withdrawal Amount: ");
            decimal amount;
            if (!decimal.TryParse(Console.ReadLine(), out amount))
            {
                Console.WriteLine("Invalid Amount");
                return;
            }

            decimal availableBalance = customer.Balance - customer.MinBalance;
            if (amount > availableBalance)
            {
                Console.WriteLine("Insufficient funds..!!!");
                return;
            }

            

            customer.Balance -= amount;

            Console.WriteLine("Withdrawal Successful!");
            Console.WriteLine($"Remaining Balance: {customer.Balance}");
        }
    }
}