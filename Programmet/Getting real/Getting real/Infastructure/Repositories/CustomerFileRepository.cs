using Getting_real.Application.Interfaces;
using Getting_real.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Getting_real.Infastructure.Repositories
{
    //The concreat class for creating a costumer in the .txt file and reading a costumer from it 
    public class CustomerFileRepository : ICustomerRepository 
    {
        private readonly string filePath;

        //"..", "..", ".." gør at det bliver vist som en sekvens 
        //"..", "..", "..", den første af de tre, gør at man går fra Net.10.0 til debug, den næste gør at man går fra debug til bin mappen, den sidste gør, at man går fra bin mappen til projektmappen.
        public CustomerFileRepository()
        {
            // BaseDirectory = ...\bin\Debug\net10.0-windows\
            // Tre niveauer op = projektmappen
            string projectFolder = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));

            string dataFolder = Path.Combine(projectFolder, "Data");
            Directory.CreateDirectory(dataFolder);

            filePath = Path.Combine(dataFolder, "Customer.txt");

            if (!File.Exists(filePath))
            {
                CreateUser("Kristina", "Swagger", 60679090, "kjeldsen@gmail.com", 1);
            }
        }
        public void CreateUser(string name, string lastName, int number, string email, int CustomerNumber)
        {
            //Creates the user and writes it to the botom of the .txt file
            using StreamWriter sw = new StreamWriter(filePath, true);
            sw.WriteLine($"{name}|{lastName}|{number}|{email}|{CustomerNumber}");
        }
        //public Customer? GetCustomer(string name, string lastName, int number, string email, int CustomerNumberID)
        //{
        //    if(!File.Exists(filePath))
        //        return null;
        //    foreach (string line in File.ReadAllLines(filePath))
        //    {
        //        if (string.IsNullOrWhiteSpace(line))
        //            continue;
        //        string[] parts = line.Split('|');
        //        if (parts.Length == 5)
                   
        //        {
        //            int parsedNumber = int.Parse(parts[2]);
        //            int customerNumber = int.Parse(parts[4]);

        //            if (parts[0] == name && parts[1] == lastName && parsedNumber == number && parts[3] == email && customerNumber == CustomerNumberID)
        //            {
        //                return new Customer(parts[0], parts[1], parsedNumber, parts[3], customerNumber);
        //            }
        //        }
        //    }
        //    return null;
        //}

        public List<Customer> GetAllCustomers()
        {
            var customers = new List<Customer>();
            
            if (!File.Exists(filePath))//returns emty if for some reason the file does not exist 
                return customers;

            foreach (string line in File.ReadAllLines(filePath)) //Go throug the file line for line 
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|'); //splits the line when | is met and puts it in a array
                if (parts.Length == 5 && //checs of alle the parts are there 
                    int.TryParse(parts[2], out int parsedNumber) &&
                    int.TryParse(parts[4], out int customerNumber))
                {
                    customers.Add(new Customer(parts[0], parts[1], parsedNumber, parts[3], customerNumber));
                }
            }

            return customers;
        }
    }
}
