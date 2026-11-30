using Getting_real.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Getting_real.Application.Interfaces
{
    public interface ICustomerRepository
    {
        //her hentes alle informationerne på kunden
        //User GetCustomer(string name, string lastName, int number, string email);
        //Her laves kunden 
        // void CreateUser(string name, string lastName, int number, string email);

        string FilePath { get; }
        void CreateUser(string name, string lastName, int number, string email, int CustomerNumber);
        User? GetCustomer(string name, string lastName, int number, string email, int CustomerNumber);
    }
}
