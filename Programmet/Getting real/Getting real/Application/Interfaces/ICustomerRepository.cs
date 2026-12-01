using Getting_real.Models;
using Getting_real.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Getting_real.Application.Interfaces
{

    //interface that defindes what can be done withe the costumers in the datafile 
    public interface ICustomerRepository
    {
        //her hentes alle informationerne på kunden
        //User GetCustomer(string name, string lastName, int number, string email);
        //Her laves kunden 
        // void CreateUser(string name, string lastName, int number, string email);

        //string FilePath { get; }

        //Saves a new costumer in the .txt file
        void CreateUser(string name, string lastName, int number, string email, int CustomerNumber);
        //Customer? GetCustomer(string name, string lastName, int number, string email, int CustomerNumber);

        //Gets alle the costomer from and makes it to a list
        List<Customer> GetAllCustomers();
    }
}
