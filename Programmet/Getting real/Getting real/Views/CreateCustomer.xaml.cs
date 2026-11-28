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

        private void btAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                User CreateUser = new User(txtbFirstName.Text, txtbLastName.Text, int.Parse(txtbNr.Text), txtbEmail.Text);
            }
            catch
            {
                MessageBox.Show("Udfyld venligst alle felterne");
            }
        }

        private void btReturn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            Close();
            
        }
    }
}
