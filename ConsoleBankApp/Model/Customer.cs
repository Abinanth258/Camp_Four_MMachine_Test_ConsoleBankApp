using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankApp.Model
{
    //Implementing costomer method 
    public class Customer
    {
        public double AccountNo { get; set; }     
        // 9-digit auto generated
        public string Name { get; set; }       
        public string AccountType { get; set; }   
        // Savings / Current
        public decimal Balance { get; set; }     
        public decimal MinBalance { get; set; }   
        public string Mobile { get; set; }        
        // 10 digits
        public string Email { get; set; }         
        public int AtmPin { get; set; }
        public bool IsActive { get; set; } = true;//is the account active or not
    }
}