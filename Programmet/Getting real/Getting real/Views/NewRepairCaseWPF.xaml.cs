using Getting_real.Application.Interfaces;
using Getting_real.Infastructure.Repositories;
using Getting_real.ViewModels;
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
    /// Interaction logic for NewRepairCaseWPF.xaml
    /// </summary>
    public partial class NewRepairCaseWPF : Window
    {
        private readonly IRepairCaseRepository repository = new RepairCaseFileRepository();
        public NewRepairCaseWPF()
        {
            InitializeComponent();
        }
        private void btAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbStelNummer.Text, out int FrameNumber) ||
                string.IsNullOrWhiteSpace(tbModel.Text) ||
                string.IsNullOrWhiteSpace(tbFejlOverskrift.Text) ||
                string.IsNullOrWhiteSpace(tbFejlBeksrivelse.Text))
            {
                MessageBox.Show("Alle felterne skal være udfyldt");
                return;
            }
            repository.CreateRepairCase(tbFejlOverskrift.Text, tbModel.Text, FrameNumber, tbFejlBeksrivelse.Text, DateTime.Now);

            Close();
        }

        private void tbStelNummer_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void tbModel_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void tbFejlOverskrift_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void tbFejlBeksrivelse_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btRegret_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
