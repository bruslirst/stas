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
    /// Логика взаимодействия для Poisk.xaml
    /// </summary>
    public partial class Poisk : Page
    {
        public Poisk()
        {
            InitializeComponent();
            Update();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void nazad1_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void pv_TextChanged(object sender, TextChangedEventArgs e)
        {
            Update();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ft.ItemsSource = Class1.context.Zakaz.ToList();
            fg.ItemsSource = Class1.context.Book.ToList();
        }
        void Update()
        {
            var T = Class1.context.Zakaz.ToList();

            if (pv.Text.Length > 0)
                T = T.Where(cx => cx.Book.Autor.ToLower().Contains(pv.Text.ToLower())).ToList();
            ft.ItemsSource = T;

        }
    }
}
