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
            string fajlba = JsonSerializer.Serialize(diakok);
            File.WriteAllText("diakok.json", fajlba);
        }
    }
}