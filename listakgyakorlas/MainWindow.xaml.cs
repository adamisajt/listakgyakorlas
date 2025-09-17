using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace listakgyakorlas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> gyumolcsok = new List<string> { "alma", "körte", "barack", "banán", "dinnye" };
        public MainWindow()
        {
            InitializeComponent();
            List<string> szinek = new List<string> { "piros","zöld","kek"};
            cmbszinek.ItemsSource = szinek;

            
            lbgyumolcsok.ItemsSource = gyumolcsok;

        }

        private void cmbszinekselectionchanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbszinek.SelectedItem != null)
            {
                lblszin.Content = cmbszinek.SelectedItem.ToString();
            }
        }

        private void btnfelvitel_Click(object sender, RoutedEventArgs e)
        {
            string ujElem = tbUj.Text.Trim();
            if (!string.IsNullOrEmpty(ujElem) && !gyumolcsok.Contains(ujElem))
            {
                gyumolcsok.Add(ujElem);
                lbgyumolcsok.Items.Refresh();
                tbUj.Clear();
            }
            else
            {
                MessageBox.Show("Az elem üres vagy már létezik a listában.");
            }
        }

        private void btntörlés_Click(object sender, RoutedEventArgs e)
        {
            if (lbgyumolcsok.SelectedItem != null)
            {
                gyumolcsok.Remove(lbgyumolcsok.SelectedItem.ToString());
                lbgyumolcsok.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Nincs kiválasztva elem a törléshez.");
            }
        }
    }
}