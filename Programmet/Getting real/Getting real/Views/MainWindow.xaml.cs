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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Getting_real.ViewModels;

namespace Getting_real
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private CustomerViewModel cvm;
        private RepairCaseViewModel rvm;
        public MainWindow()
        {
            InitializeComponent();
            cvm = new CustomerViewModel();
            lbCustomers.DataContext = cvm;


            rvm = new RepairCaseViewModel();
            dgRepairCases.DataContext = rvm;
        }

        private void btNewCustomer_Click(object sender, RoutedEventArgs e)
        {
            //When the buton is pressed it opens the CreateCoustomer Window and Loads the list of customers
            CreateCustomer create = new CreateCustomer();
            create.ShowDialog();
            cvm.LoadCustomers();
        }

        private void Button_Click_Rep(object sender, RoutedEventArgs e)
        {
            NewRepairCaseWPF create = new NewRepairCaseWPF();
            create.ShowDialog();
            rvm.LoadRepairCases();

        }
    }
}
