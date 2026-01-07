using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankApp.Model
{
    public class DepositService
    {//implementation dictionary kay vlaue pairs

        private Dictionary<double, Customer> customers;

        public DepositService(Dictionary<double, Customer> customers)//iherit the customer dictionary ot hte deposit
        {
            this.customers = customers;
        }

        public void Execute()
        {//input from user
            Console.Write("Enter Account Number: ");
            double accNo;
            if (!double.TryParse(Console.ReadLine(), out accNo))//check wheather the account no is invalid
            {
                Console.WriteLine("Invalid Account Number");
                return;
            }
            //check wheather it is in or not in the customer id
            if (!customers.ContainsKey(accNo))
            {
                Console.WriteLine("Account number not found..!!!");
                return;
            }
            if (!customers[accNo].IsActive)//check wheather it is active or not
            {
                Console.WriteLine("Account is inactive. Deposit not allowed.");
                return;
            }

            Console.Write("Enter Deposit Amount: ");
            decimal amount;
            if (!decimal.TryParse(Console.ReadLine(), out amount))//check whether it is in integer or not
            {
                Console.WriteLine("Invalid Amount");
                return;
            }
            

            customers[accNo].Balance += amount;//increase blance +already added value

            Console.WriteLine("Amount Deposited Successfully");
            Console.WriteLine($"Updated Balance: {customers[accNo].Balance}");//print the updated balance
        }
    }
}