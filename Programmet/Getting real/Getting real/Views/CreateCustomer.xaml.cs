using Getting_real.Application.Interfaces;
using Getting_real.Infastructure.Repositories;
using Getting_real.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Getting_real
{
    /// <summary>
    /// Interaction logic for CreateCostumer.xaml
    /// </summary>
    public partial class CreateCustomer : Window
    {
      
        public User CreateUser { get; set; }
        public CreateCustomer()
        {
            InitializeComponent();

        }

        private readonly ICustomerRepository repository = new CustomerFileRepository();

        private void btAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtbLastName.Text) ||
                string.IsNullOrWhiteSpace(txtbEmail.Text) ||
                !int.TryParse(txtbNr.Text, out int number) ||
                !int.TryParse(txtbCustomerNumber.Text, out int CustomerNumber))
            {
                MessageBox.Show("Udfyld venligst alle felterne korrekt");
                return;
            }

            repository.CreateUser(txtbFirstName.Text, txtbLastName.Text, number, txtbEmail.Text, CustomerNumber);

            MessageBox.Show("Kunden er gemt i:\n" + repository.FilePath);
        }

        private void btReturn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            Close();
            
        }
    }
}
