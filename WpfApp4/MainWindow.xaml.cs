
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace pizzarendeleswpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            datGrid.ItemsSource = Pizzak;
        }

        public class Pizza
        {
            public string Pizzaadatai { get; set; }
            public int Ar { get; set; }

            public Pizza(string pizzadatai, int ar)
            {
                Pizzaadatai = pizzadatai;
                Ar = ar;
            }
        }

        public List<Pizza> Pizzak = new List<Pizza>();
        int osszeg = 0;
        private void hozzaad(object sender, RoutedEventArgs e)
        {
            string tetel = "";
            int ar = 0;
            if (m27.IsChecked == true)
            {
                tetel += "27 cm-es pizza ";
                ar += 2000;
            }
            else if (m32.IsChecked == true)
            {
                tetel += "32 cm-es pizza ";
                ar += 3000;
            }
            else if (m50.IsChecked == true)
            {
                tetel += "50 cm-es pizza ";
                ar += 5000;
            }

            ComboBoxItem kivalasztottAlap =
                alap.SelectedItem as ComboBoxItem;

            if (kivalasztottAlap != null)
            {
                tetel += kivalasztottAlap.Content.ToString() + " alap ";
            }
            if (sajt.IsChecked == true)
            {
                tetel += "Extra sajt ";
                ar += 300;
            }
            if (sonka.IsChecked == true)
            {
                tetel += "Sonka ";
                ar += 400;
            }
            if (kukorica.IsChecked == true)
            {
                tetel += "Kukorica ";
                ar += 200;
            }

            ComboBoxItem kivalasztottUdito =
                udito.SelectedItem as ComboBoxItem;

            if (kivalasztottUdito != null)
            {
                string ital = kivalasztottUdito.Content.ToString();
                tetel += ital;
                if (ital.Contains("500"))
                {
                    ar += 500;
                }
            }

            Pizzak.Add(new Pizza(tetel, ar));
            osszeg += ar;
            datGrid.Items.Refresh();
            vegosszeg.Content = "Végösszeg: " + osszeg + " Ft";
            sajt.IsChecked = false;
            sonka.IsChecked = false;
            kukorica.IsChecked = false;
            udito.SelectedIndex = 0;
        }

        private void RendelesLead(object sender, RoutedEventArgs e)
        {
            if (Pizzak.Count == 0)
            {
                MessageBox.Show("Először adj hozzá egy pizzát!");
                return;
            }
            if (nev.Text.Trim() == "" ||
                telefonszam.Text.Trim() == "" ||
                utca.Text.Trim() == "")
            {
                MessageBox.Show("Kérlek töltsd ki az összes adatot!");
                return;
            }

            MessageBox.Show(
                "Sikeres rendelés!\n\n" +
                "Név: " + nev.Text + "\n" +
                "Telefonszám: " + telefonszam.Text + "\n" +
                "Cím: " + utca.Text + "\n\n" +
                "Fizetendő: " + osszeg + " Ft",
                "Rendelés");

            Pizzak.Clear();
            datGrid.Items.Refresh();
            osszeg = 0;
            vegosszeg.Content = "Végösszeg: 0 Ft";
            nev.Clear();
            telefonszam.Clear();
            utca.Clear();
        }
    }
}
