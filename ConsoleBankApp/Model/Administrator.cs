using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankApp.Model
{
    public abstract class Administrator
    {
        // Protected so subclasses or service classes can access
        protected Dictionary<double, Customer> customers = new Dictionary<double, Customer>();

        // Abstract operations
        public abstract void AddCustomer();
        public abstract void UpdateCustomer();
        public abstract void DisplayCustomer();
        public abstract void Deposit();
        public abstract void Withdrawal();
    }
}