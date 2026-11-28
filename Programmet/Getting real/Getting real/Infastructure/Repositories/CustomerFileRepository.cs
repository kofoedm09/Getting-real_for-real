using Getting_real.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Getting_real.Infastructure.Repositories
{
    public class CustomerFileRepository : ICustomerRepository 
    {
        private readonly string filePath;

        //"..", "..", ".." gør at det bliver vist som en sekvens 
        //"..", "..", "..", den første af de tre, gør at man går fra Net.10.0 til debug, den næste gør at man går fra debug til bin mappen, den sidste gør, at man går fra bin mappen til projektmappen.
        public CustomerFileRepository()
        {
            string projectFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));

            //Her laves en folder, hvor "Userne" bliver gemt.
            string dataFolder = Path.Combine(projectFolder, "Data");

            //Her henviser vi til "dataFolder".
            Directory.CreateDirectory(dataFolder);

            filePath = Path.Combine(dataFolder, "Customer.txt");

            //Her opretter vi en "falsk" kunde, for at tjekke, om det bliver gemt.
            if (!File.Exists(filePath))
            {
                CreateUser();
            }
        }
        public void CreateUser(string name, string lastName, int number, string email)
        {
            using StreamWriter sw = new StreamWriter(filePath, true);
            sw.WriteLine($"{name}|{lastName}|{number}|{email}");
        }
    }
}
