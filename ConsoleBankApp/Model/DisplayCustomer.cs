using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankApp.Model
{
    public class DisplayCustomerService
    {
        private Dictionary<double, Customer> customers;

        public DisplayCustomerService(Dictionary<double, Customer> customers)
        {
            this.customers = customers;
        }

        public void Execute()//execute automatically 
        {
            if (customers.Count == 0)//check wheather te customer is available or not
            {
                Console.WriteLine("No customers available");
                return;
            }

            Console.WriteLine("\nATM");

            foreach (var entry in customers)//loop for printintg customer details
            {//Entry value
                Customer c = entry.Value;//each loop the entry value inclease and assign it to the c
                Console.WriteLine($"Account Number: {c.AccountNo}");

                Console.WriteLine($"Name of the client:{c.Name}");

                Console.WriteLine($"Account Number :{c.AccountNo} Account Type:{c.AccountType}");

                Console.WriteLine($"Account Number :{c.AccountNo}, Balance:{c.Balance}");

                Console.WriteLine($"Account Number :{c.AccountNo}, Min Balance: {c.MinBalance}");

                Console.WriteLine($"Customer Name :{c.Name}  Mobile:{c.Mobile}");

                Console.WriteLine($"Customer Name :{c.Name} Email:{c.Email}");

                Console.WriteLine($"Account Number :{c.AccountNo} ATM PIN: {c.AtmPin}");

                Console.WriteLine($"Account Status: {(c.IsActive ? "Active" : "Inactive")}");


            }
        }
    }
}
