using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Getting_real.Models
{
    public class Customer
    {
        public string Name {  get; set; }
        public string LastName { get; set; }
        public int Number {  get; set; }
        public string Email { get; set; }
        public int CustomerID { get; set; }

        //Collects the 2 names to a full name for the UI
        public string FullName => $"{Name} {LastName}"; // hello 

        public Customer(string name, string lastName, int number, string email, int customerID)
        {
            //Constructor for a customer med alle de parametre der skal bruges 
            Name = name;
            LastName = lastName;
            Number = number;
            Email = email;
            CustomerID = customerID;
        }
    }
}
