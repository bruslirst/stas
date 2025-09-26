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
    /// Логика взаимодействия для AddEditSotrudniki.xaml
    /// </summary>
    public partial class AddEditSotrudniki : Page
    {
        Sotrudniki Table_4;
        bool checkNew;
        public AddEditSotrudniki(Sotrudniki c)
        {
            InitializeComponent();
            if (c == null)
            {
                c = new Sotrudniki() { data_rojdenia = DateTime.Now.Date };
                checkNew = true;
            }
            else
                checkNew = false;
            DataContext = Table_4 = c;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (checkNew)
            {
                Class1.context.Sotrudniki.Add(Table_4);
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
