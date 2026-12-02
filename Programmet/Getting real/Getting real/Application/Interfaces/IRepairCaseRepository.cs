using Getting_real.Models;
using Getting_real.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Getting_real.Application.Interfaces
{
    public interface IRepairCaseRepository
    {
        //Saves a new costumer in the .txt file
        void CreateRepairCase (string defectDesc, string defectHeader, int frameNumber, string model, DateTime startDate);
        //Customer? GetCustomer(string name, string lastName, int number, string email, int CustomerNumber);

        //Gets alle the costomer from and makes it to a list
        List<RepairCase> GetAllRepairCases();
    }
}
