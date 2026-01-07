using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankApp.Model
{
    public class UpdateCustomerService
    {
        //inherit the dictionary data of the customers
        private Dictionary<double, Customer> customers;

        public UpdateCustomerService(Dictionary<double, Customer> customers)
        {
            this.customers = customers;
        }

        public void Execute()
        {
            //get user input
            Console.Write("Enter Account Number to Update: ");
            double accNo;
            if (!double.TryParse(Console.ReadLine(), out accNo))//check wheather it is numeric or not
            {
                Console.WriteLine("Invalid Account Number");
                return;
            }

            if (!customers.ContainsKey(accNo))//check wheather it is exists
            {
                Console.WriteLine("Account number not found..!!!");
                return;
            }

            Customer customer = customers[accNo];//if it is then it shows

            // 🔹 Update Account Status
            Console.WriteLine($"Current Account Status: {(customer.IsActive ? "Active" : "Inactive")}");
            Console.Write("Do you want to change account status? (Y/N): ");
            string statusChoice = Console.ReadLine()?.ToUpper();//take choce to change the active status

            if (statusChoice == "Y")
            {
                customer.IsActive = !customer.IsActive;//if it is true then change it into false ||if it is false change it into true
                Console.WriteLine($"Account Status Updated to: {(customer.IsActive ? "Active" : "Inactive")}");
            }

            // 🔹 Update Mobile
            Console.Write($"Current Mobile: {customer.Mobile}\nEnter New Mobile (or press Enter to skip): ");
            string newMobile = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(newMobile))//check weather the number given is empty or nut if it not it enters or else it pass to next
            {
                if (newMobile.Length != 10 )
                {
                    Console.WriteLine("Invalid Mobile Number");
                    return;
                }
                customer.Mobile = newMobile;
            }

            // 🔹 Update Email
            Console.Write($"Current Email: {customer.Email}\nEnter New Email (or press Enter to skip): ");
            string newEmail = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(newEmail))//check weather the number given is empty or nut if it not it enters or else it pass to next
            {
                customer.Email = newEmail;
            }

            Console.WriteLine("Customer details updated successfully!");
        }
    }
}