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
    public class CustomerFileRepository : ICustomerRepository 
    {
        private readonly string filePath;

        public string FilePath => filePath;
       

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
                CreateUser("Kristina", "Swagger", 60679090, "kjeldsen@gmail.com", 0001);
            }
        }
        public void CreateUser(string name, string lastName, int number, string email, int CustomerNumber)
        {
            using StreamWriter sw = new StreamWriter(filePath, true);
            sw.WriteLine($"{name}|{lastName}|{number}|{email}|{CustomerNumber}");
        }
        public User? GetCustomer(string name, string lastName, int number, string email, int CustomerNumberID)
        {
            if(!File.Exists(filePath))
                return null;
            foreach (string Line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(Line))
                    continue;
                string[] Parts = Line.Split('|');
                if (Parts.Length == 5)
                   
                {
                    int parsedNumber = int.Parse(Parts[2]);
                    int CustomerNumber = int.Parse(Parts[4]);

                    if (Parts[0] == name && Parts[1] == lastName && parsedNumber == number && Parts[3] == email && CustomerNumber == CustomerNumberID)
                    {
                        return new User(Parts[0], Parts[1], parsedNumber, Parts[3], CustomerNumber);
                    }
                }
            }
            return null;
        }
    }
}
