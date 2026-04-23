using System.Collections.ObjectModel;
using System.Windows;

namespace Databáze
{
    public partial class MainWindow : Window
    {
        ObservableCollection<Kopacky> kopacky = new ObservableCollection<Kopacky>();

        public MainWindow()
        {
            InitializeComponent();

            // 5 kopaček
            kopacky.Add(new Kopacky { Nazev = "Mercurial", Znacka = "Nike", Model = "Superfly 9", Typ = "FG", Cena = 5999, JeDostupna = true });
            kopacky.Add(new Kopacky { Nazev = "Predator", Znacka = "Adidas", Model = "Edge", Typ = "FG", Cena = 5499, JeDostupna = true });
            kopacky.Add(new Kopacky { Nazev = "Future", Znacka = "Puma", Model = "Z 1.4", Typ = "AG", Cena = 4999, JeDostupna = false });
            kopacky.Add(new Kopacky { Nazev = "Tiempo", Znacka = "Nike", Model = "Legend 10", Typ = "FG", Cena = 5299, JeDostupna = true });
            kopacky.Add(new Kopacky { Nazev = "Copa", Znacka = "Adidas", Model = "Pure", Typ = "TF", Cena = 2999, JeDostupna = false });

            dgKnihy.ItemsSource = kopacky;
        }

        private void Button_Pridat(object sender, RoutedEventArgs e)
        {
            double cena;
            if (!double.TryParse(tbCena.Text, out cena))
            {
                MessageBox.Show("Zadej správnou cenu!");
                return;
            }

            kopacky.Add(new Kopacky
            {
                Nazev = tbNazev.Text,
                Znacka = tbZnacka.Text,
                Model = tbModel.Text,
                Typ = tbTyp.Text,
                Cena = cena,
                JeDostupna = cbDostupna.IsChecked == true
            });
        }

        private void Button_Smazat(object sender, RoutedEventArgs e)
        {
            if (dgKnihy.SelectedItem is Kopacky vybrana)
            {
                kopacky.Remove(vybrana);
            }
        }

        private void Button_Upravit_Click(object sender, RoutedEventArgs e)
        {
            if (dgKnihy.SelectedItem is Kopacky vybrana)
            {
                double cena;
                if (!double.TryParse(tbCena.Text, out cena))
                {
                    MessageBox.Show("Zadej správnou cenu!");
                    return;
                }

                vybrana.Nazev = tbNazev.Text;
                vybrana.Znacka = tbZnacka.Text;
                vybrana.Model = tbModel.Text;
                vybrana.Typ = tbTyp.Text;
                vybrana.Cena = cena;
                vybrana.JeDostupna = cbDostupna.IsChecked == true;

                dgKnihy.Items.Refresh();
            }
        }

        private void Button_vycistit(object sender, RoutedEventArgs e)
        {
            tbNazev.Clear();
            tbZnacka.Clear();
            tbModel.Clear();
            tbTyp.Clear();
            tbCena.Clear();
            cbDostupna.IsChecked = false;
        }

        private void Button_Nacist_do_formulare(object sender, RoutedEventArgs e)
        {
            if (dgKnihy.SelectedItem is Kopacky vybrana)
            {
                tbNazev.Text = vybrana.Nazev;
                tbZnacka.Text = vybrana.Znacka;
                tbModel.Text = vybrana.Model;
                tbTyp.Text = vybrana.Typ;
                tbCena.Text = vybrana.Cena.ToString();
                cbDostupna.IsChecked = vybrana.JeDostupna;
            }
        }
    }
}