using Getting_real.Application.Interfaces;
using Getting_real.Infastructure.Repositories;
using Getting_real.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Getting_real.ViewModels
{
    public class RepairCaseViewModel : INotifyPropertyChanged
    {
        private readonly IRepairCaseRepository RepairCaseRepo;
        public ObservableCollection<RepairCase> FilteredRepairCases { get; set; } = new();
        private RepairCase? selectedRepairCase; //Backingfield for the costumer that is choosen 
        public RepairCase? SelectedRepairCase
        {
            get => selectedRepairCase;
            set
            {
                selectedRepairCase = value; //Gives the UI notes to update the right side when a costumer is chosen
                OnPropertyChanged();
            }
        }

        public RepairCaseViewModel()
        {
            RepairCaseRepo = new RepairCaseFileRepository();
            LoadRepairCases(); //when the ViewModel is createt the costumer is read
        }

        public void LoadRepairCases() //Rereats all the costumers from the file and updates it
        {
            FilteredRepairCases.Clear();
            foreach (var c in RepairCaseRepo.GetAllRepairCases())
            {
                FilteredRepairCases.Add(c);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
