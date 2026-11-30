using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Getting_real.Models
{
    public class User
    {
        public string Name;
        public string LastName;
        public int Number;
        public string Email;
        public int CustomerID;

        public User(string name, string lastName, int number, string email, int customerID)
        {
            Name = name;
            LastName = lastName;
            Number = number;
            Email = email;
            CustomerID = customerID;
        }
        
        public string GetName()
        {
            return Name;
        }
        public string GetLastName()
        {
            return LastName;
        }
        public int GetNumber()
        {
            return Number;
        }
        public string GetEmail()
        {
            return Email;
        }
        public int GetCustomerID()
        {
            return CustomerID;
        }
    }
}
