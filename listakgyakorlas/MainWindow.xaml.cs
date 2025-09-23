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

namespace folyojatek
{
    public partial class MainWindow : Window
    {
        List<string> baloldal = new List<string> { "Káposzta", "Kecske", "Farkas", "Gazda" };
        List<string> jobboldal = new List<string>();
        bool g_bal = true;

        public MainWindow()
        {
            InitializeComponent();
            UpdateUI();
        }

        void UpdateUI()
        {
            LeftList.ItemsSource = null;
            LeftList.ItemsSource = baloldal;
            RightList.ItemsSource = null;
            RightList.ItemsSource = jobboldal;

            BtnToRight.IsEnabled = g_bal;
            BtnToLeft.IsEnabled = !g_bal;
        }

        private void BtnToRight_Click(object sender, RoutedEventArgs e)
        {
            Move(g_baloldalonvn: true);
        }

        private void BtnToLeft_Click(object sender, RoutedEventArgs e)
        {
            Move(g_baloldalonvn: false);
        }

        void Move(bool g_baloldalonvn)
        {
            List<string> fromSide = g_baloldalonvn ? baloldal : jobboldal;
            List<string> toSide = g_baloldalonvn ? jobboldal : baloldal;

            string selectedItem = null;
            if (g_baloldalonvn)
                selectedItem = (string)LeftList.SelectedItem;
            else
                selectedItem = (string)RightList.SelectedItem;

            if (selectedItem == "Gazda")
            {
                MessageBox.Show("Nem mozgathatod csak a gazdát. Válassz egy tárgyat, vagy ne válassz semmit!");
                return;
            }

            if (selectedItem == null)
            {
                if (!fromSide.Contains("Gazda"))
                {
                    MessageBox.Show("A gazda nincs ezen az oldalon.");
                    return;
                }
                fromSide.Remove("Gazda");
                toSide.Add("Gazda");
            }
            else
            {
                if (!fromSide.Contains("Gazda") || !fromSide.Contains(selectedItem))
                {
                    MessageBox.Show("Nem mozgatható a kiválasztott elem.");
                    return;
                }
                fromSide.Remove("Gazda");
                fromSide.Remove(selectedItem);
                toSide.Add("Gazda");
                toSide.Add(selectedItem);
            }

            g_bal = !g_bal;
            UpdateUI();

            if (IsGameLost())
            {
                MessageBox.Show("Játék vége, valaki megette a másikat!");
                Ujjatek();
                return;
            }
            if (Megnyerve())
            {
                MessageBox.Show("Gratulálok, megnyerted a játékot!");
                Ujjatek();
                return;
            }
        }

        bool IsGameLost()
        {
            if (!baloldal.Contains("Gazda"))
            {
                if (baloldal.Contains("Kecske") && baloldal.Contains("Káposzta")) return true;
                if (baloldal.Contains("Farkas") && baloldal.Contains("Kecske")) return true;
            }
            if (!jobboldal.Contains("Gazda"))
            {
                if (jobboldal.Contains("Kecske") && jobboldal.Contains("Káposzta")) return true;
                if (jobboldal.Contains("Farkas") && jobboldal.Contains("Kecske")) return true;
            }
            return false;
        }

        bool Megnyerve()
        {
            return jobboldal.Contains("Káposzta") && jobboldal.Contains("Kecske") && jobboldal.Contains("Farkas");
        }

        void Ujjatek()
        {
            baloldal = new List<string> { "Káposzta", "Kecske", "Farkas", "Gazda" };
            jobboldal = new List<string>();
            g_bal = true;
            UpdateUI();
        }
    }
}