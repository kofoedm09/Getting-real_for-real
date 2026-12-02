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
    internal class RepairCaseFileRepository : IRepairCaseRepository
    {
        private readonly string filePath;

        //"..", "..", ".." gør at det bliver vist som en sekvens 
        //"..", "..", "..", den første af de tre, gør at man går fra Net.10.0 til debug, den næste gør at man går fra debug til bin mappen, den sidste gør, at man går fra bin mappen til projektmappen.
        public RepairCaseFileRepository()
        {
            // BaseDirectory = ...\bin\Debug\net10.0-windows\
            // Tre niveauer op = projektmappen
            string projectFolder = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));

            string dataFolder = Path.Combine(projectFolder, "Data");
            Directory.CreateDirectory(dataFolder);

            filePath = Path.Combine(dataFolder, "RepairCases.txt");

            //if (!File.Exists(filePath))
            //{
            //    CreateUser("Kristina", "Swagger", 60679090, "kjeldsen@gmail.com", 1);
            //}
        }
        public void CreateRepairCase(string defectDesc, string defectHeader, int frameNumber, string model)
        {
            //Creates the user and writes it to the botom of the .txt file
            using StreamWriter sw = new StreamWriter(filePath, true);
            sw.WriteLine($"{defectDesc}|{defectHeader}|{frameNumber}|{model}");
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

        public List<RepairCase> GetAllRepairCases()
        {
            var repairCase = new List<RepairCase>();

            if (!File.Exists(filePath))//returns emty if for some reason the file does not exist 
                return repairCase;

            foreach (string line in File.ReadAllLines(filePath)) //Go throug the file line for line 
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|'); //splits the line when | is met and puts it in a array
                if (parts.Length == 4 && //checs of alle the parts are there 
                    int.TryParse(parts[2], out int parsedFrameNumber));
                {
                    repairCase.Add(new RepairCase(parts[0], parts[1], parsedFrameNumber, parts[3]));
                }
            }

            return repairCase;
        }
    }
}
