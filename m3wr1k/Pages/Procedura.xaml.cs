using m3wr1k.AppData;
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

namespace m3wr1k.Pages
{
    /// <summary>
    /// Логика взаимодействия для Procedura.xaml
    /// </summary>
    public partial class Procedura : Page
    {
        public Procedura()
        {
            InitializeComponent();
            Kb1.ItemsSource = Class1.context.Izdatelstvo.ToList();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void Kb1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateData();
        }
        private void UpdateData()
        {
            var selectName = Kb1.SelectedItem as Izdatelstvo;
            var filteredData = Class1.context.Izdatelstvo.ToList();

            if (selectName != null)
            {
                filteredData = filteredData.Where(x => x.name == selectName.name).ToList();
            }

            if (selectName != null && !string.IsNullOrEmpty(selectName.name))
            {
                filteredData = filteredData.Where(x => x.name.Contains(selectName.name)).ToList();
            }
            var vib = filteredData
                .Select(x => new
                {
                    x.id_izdatelstva,
                    x.name,
                    x.siti,
                    x.adress

                })
                .ToList();

            rr.ItemsSource = vib;
            MessageBox.Show($"Издательство достоверное", "Сертифицировано", MessageBoxButton.OK, MessageBoxImage.Question);
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            rr.ItemsSource = Class1.context.Book.ToList();
        }
    }
}
