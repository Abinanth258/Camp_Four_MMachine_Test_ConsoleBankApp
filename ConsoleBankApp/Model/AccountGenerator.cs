using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankApp.Model
{
    public class AccountGenerator
    {
        // Starting values for account number and PIN
        private double accountNo = 123456780;
        // first account number
        private int pin = 1000;               
        // first ATM pin

        // Return a new account number and increment for next
        public double GenerateAccountNo()
        {
            return accountNo++;//increases values when each tie the new user added
        }

        // Return a new ATM pin and increment for next
        public int GeneratePin()
        {
            return pin++;
        }
    }
}