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
    /// Логика взаимодействия для AddEditIzdatelstvo.xaml
    /// </summary>
    public partial class AddEditIzdatelstvo : Page
    {
        Izdatelstvo Table_2;
        bool checkNew;
        public AddEditIzdatelstvo(Izdatelstvo c)
        {
            InitializeComponent();
            if (c == null)
            {
                Table_2 = new Izdatelstvo();
                checkNew = true;
            }
            else
                checkNew = false;
            DataContext = Table_2 = c;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (checkNew)
            {
                Class1.context.Izdatelstvo.Add(Table_2);
            }
            try
            {
                Class1.context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Nav.MainFrame.GoBack();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
