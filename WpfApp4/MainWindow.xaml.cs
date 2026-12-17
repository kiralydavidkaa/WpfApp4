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

namespace pizzarendeleswpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public class Pizza
        {
            public string Pizzadatai { get; set; }
            public Pizza(string pizzadatai)
            {
                Pizzadatai = pizzadatai;
            }
        }
        public List<Pizza> Pizzak = new List<Pizza>();
        private void hozzaad(object sender, RoutedEventArgs e)
        {
            string tetel = "";
            int ar = 0;
            if (m27.IsChecked == true)
            {
                tetel += "27 cm-es pizza";
                ar += 2000;
            }
            else if (m32.IsChecked == true)
            {
                tetel += "32 cm-es pizza";
                ar += 3000;
            }
            else if (m50.IsChecked == true)
            {
                tetel += "50 cm-es pizza";
                ar += 5000;
            }
            else
                tetel += "Nincs kiválasztva pizza méret";
            tetel += "" + alap.Text + "alap,";
            if (sajt.IsChecked == true)
                tetel += "extra sajttal,";

            Pizzak.Add(new Pizza(tetel));

            dataGrid.ItemsSource = Pizzak;
            dataGrid.Items.Refresh();
        }

        private void RendelesLead(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Rendelés leadva!");
            Pizzak.Clear();
        }
    }
}