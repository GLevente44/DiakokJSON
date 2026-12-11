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
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace DiakokJSON
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            string diakokString = File.ReadAllText("diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(diakokString);
            dataGrid.ItemsSource = diakok;
        }

        private void Hozzaadas(object sender, RoutedEventArgs e)
        {
            Diak d1 = new Diak(new Nev(keresztNev.Text, vezetekNev.Text), teloSzam.Text, email.Text, int.Parse(zsebPenz.Text), teloTipus.Text);
            diakok.Add(d1);
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(diakok);
            File.WriteAllText("diakok.json", fajlba);
        }


        private void Kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(diakok);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void Torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                var d = dataGrid.SelectedItem as Diak;
                diakok.Remove(d);
                Kiiras();
            }
        }

        private void Modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                var d = dataGrid.SelectedItem as Diak;

                d.név.keresztnév = keresztNev.Text;
                d.név.vezetéknév = vezetekNev.Text;
                d.telefonszám = teloSzam.Text;
                d.emailcím = email.Text;
                d.zsebpénz = int.Parse(zsebPenz.Text);
                d.telefonTípus = teloTipus.Text;
                Kiiras();
            }
        }

        private void Kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                var d = dataGrid.SelectedItem as Diak;
                keresztNev.Text = d.név.keresztnév;
                vezetekNev.Text = d.név.vezetéknév;
                teloSzam.Text = d.telefonszám;
                email.Text = d.emailcím;
                zsebPenz.Text = "" + d.zsebpénz;
                teloTipus.Text = d.telefonTípus;
            }
        }
    }
}