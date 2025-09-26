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
    /// Логика взаимодействия для Spravka.xaml
    /// </summary>
    public partial class Spravka : Page
    {
        public Spravka()
        {
            InitializeComponent();
        }

        private void rebut_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditBook((sender as Button).DataContext as Book));
        }

        private void rebut1_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditIzdatelstvo((sender as Button).DataContext as Izdatelstvo));
        }

        private void rebut2_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditPokupateli((sender as Button).DataContext as Pokupateli));
        }

        private void rebut3_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditSotrudniki((sender as Button).DataContext as Sotrudniki));
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditBook(null));
        }

        private void AddBtn1_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditIzdatelstvo(null));
        }

        private void AddBtn2_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditPokupateli(null));
        }

        private void AddBtn3_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditSotrudniki(null));
        }

        private void udalit_Click(object sender, RoutedEventArgs e)
        {
            var delBooks = grup1.SelectedItems.Cast<Book>().ToList();
            foreach (var delBook in delBooks)
                if (Class1.context.Book.Any(x => x.id_book == delBook.id_book))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delBooks.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.Book.RemoveRange(delBooks);
            try
            {
                Class1.context.SaveChanges();
                grup1.ItemsSource = Class1.context.Book.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void udalit1_Click(object sender, RoutedEventArgs e)
        {
            var delIzdatelstvoo = grup2.SelectedItems.Cast<Izdatelstvo>().ToList();
            foreach (var delIzdatelstvo in delIzdatelstvoo)
                if (Class1.context.Izdatelstvo.Any(x => x.id_izdatelstva == delIzdatelstvo.id_izdatelstva))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delIzdatelstvoo.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.Izdatelstvo.RemoveRange(delIzdatelstvoo);
            try
            {
                Class1.context.SaveChanges();
                grup2.ItemsSource = Class1.context.Izdatelstvo.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void udalit2_Click(object sender, RoutedEventArgs e)
        {
            var delPokupatelii = grup3.SelectedItems.Cast<Pokupateli>().ToList();
            foreach (var delPokupateli in delPokupatelii)
                if (Class1.context.Pokupateli.Any(x => x.id_pokup == delPokupateli.id_pokup))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delPokupatelii.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.Pokupateli.RemoveRange(delPokupatelii);
            try
            {
                Class1.context.SaveChanges();
                grup3.ItemsSource = Class1.context.Pokupateli.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void udalit3_Click(object sender, RoutedEventArgs e)
        {
            var delSotrudnikii = grup4.SelectedItems.Cast<Sotrudniki>().ToList();
            foreach (var delSotrudniki in delSotrudnikii)
                if (Class1.context.Sotrudniki.Any(x => x.id_sotr == delSotrudniki.id_sotr))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delSotrudnikii.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.Sotrudniki.RemoveRange(delSotrudnikii);
            try
            {
                Class1.context.SaveChanges();
                grup4.ItemsSource = Class1.context.Sotrudniki.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void nazad3_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void nazad_Click_1(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void nazad1_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void nazad2_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            grup1.ItemsSource = Class1.context.Book.ToList();
            grup2.ItemsSource = Class1.context.Izdatelstvo.ToList();
            grup3.ItemsSource = Class1.context.Pokupateli.ToList();
            grup4.ItemsSource = Class1.context.Sotrudniki.ToList();
        }
    }
}
