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
    /// Логика взаимодействия для Ucet.xaml
    /// </summary>
    public partial class Ucet : Page
    {
        public Ucet()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            zakazt.ItemsSource = Class1.context.Zakaz.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditZakaz((sender as Button).DataContext as Zakaz));
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditZakaz(null));
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var delzakazz = zakazt.SelectedItems.Cast<Zakaz>().ToList();
            foreach (var delzakaz in delzakazz)
                if (Class1.context.Zakaz.Any(x => x.id_zakaza == delzakaz.id_zakaza))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delzakazz.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.Zakaz.RemoveRange(delzakazz);
            try
            {
                Class1.context.SaveChanges();
                zakazt.ItemsSource = Class1.context.Zakaz.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
