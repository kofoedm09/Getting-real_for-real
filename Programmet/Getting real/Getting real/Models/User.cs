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

        public User(string name, string lastName, int number, string email)
        {
            Name = name;
            LastName = lastName;
            Number = number;
            Email = email;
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
    }
}
