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
using Microsoft.Office.Interop.Excel;
using Page = System.Windows.Controls.Page;
using Excel = Microsoft.Office.Interop.Excel;



namespace m3wr1k.Pages
{
    /// <summary>
    /// Логика взаимодействия для Othcet.xaml
    /// </summary>
    public partial class Othcet : Page
    {
        public Othcet()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Excel.Application app = new Excel.Application
            {
                Visible = true,
                SheetsInNewWorkbook = 1
            };
            Excel.Workbook workBook = app.Workbooks.Add(Type.Missing);
            app.DisplayAlerts = false;
            Excel.Worksheet s = (Excel.Worksheet)app.Worksheets.get_Item(1);
            s.Name = "Отчёт на тему \"Книга\"";
            Excel.Range r = s.get_Range("A1");
            r.Font.Bold = true;
            r.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
            r.HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter;
            s.Cells[1, 1].Value = "Отчёт на тему\"Книга\"";
            Range r1 = s.Cells[1, 1];
            Range r2 = s.Cells[1, 10];
            Range Vr = (Range)s.get_Range(r1, r2);
            Vr.Merge();
            Excel.Range zvan = s.get_Range("A3", "J3");
            zvan.Font.Bold = true;
            zvan.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;
            zvan.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
            zvan.Rows.RowHeight = 25;
            s.Cells[3, 1].Value = "Номер книги";
            s.Cells[3, 2].Value = "Автор";
            s.Cells[3, 3].Value = "Название книги";
            s.Cells[3, 4].Value = "Издательство";
            s.Cells[3, 5].Value = "Год издательства";
            s.Cells[3, 6].Value = "Цена";
            s.Cells[3, 7].Value = "Итоги";
            int currow = 4;
            var p = Class1.context.Book.ToList();
            foreach (var item in p)
            {
                s.Cells[currow, 1].Value = item.id_book;
                s.Cells[currow, 2].Value = item.Autor;
                s.Cells[currow, 3].Value = item.Name;
                s.Cells[currow, 4].Value = item.Izdatelstvo;
                s.Cells[currow, 5].Value = item.god_izdania;
                s.Cells[currow, 6].Value = item.Price;
                s.Cells[currow, 7].Value = item.Price * item.id_book;
                currow++;
            }
            s.Columns.AutoFit();
            Excel.Range borderRange = s.Range["A3:I13"];
            borderRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            borderRange.Borders.Weight = Excel.XlBorderWeight.xlThin;
        }



        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Excel.Application app = new Excel.Application
            {
                Visible = true,
                SheetsInNewWorkbook = 1
            };
            Excel.Workbook workBook = app.Workbooks.Add(Type.Missing);
            app.DisplayAlerts = false;
            Excel.Worksheet s = (Excel.Worksheet)app.Worksheets.get_Item(1);
            s.Name = "Отчёт на тему \"Учёта книг\"";
            Excel.Range r = s.get_Range("A1");
            r.Font.Bold = true;
            r.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
            r.HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter;
            s.Cells[1, 1].Value = "Отчёт на тему\"Учёта книг\"";
            Range r1 = s.Cells[1, 1];
            Range r2 = s.Cells[1, 10];
            Range Vr = (Range)s.get_Range(r1, r2);
            Vr.Merge();
            Excel.Range zvan = s.get_Range("A3", "J3");
            zvan.Font.Bold = true;
            zvan.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;
            zvan.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
            zvan.Rows.RowHeight = 25;
            s.Cells[3, 1].Value = "Номер книги";
            s.Cells[3, 2].Value = "Автор";
            s.Cells[3, 3].Value = "Название книги";
            s.Cells[3, 4].Value = "Дата заказа";
            s.Cells[3, 5].Value = "Год издательства";
            s.Cells[3, 6].Value = "Цена";
            s.Cells[3, 7].Value = "Фамилия сотрудника";
            s.Cells[3, 8].Value = "Фамилия покупателя";
            s.Cells[3, 9].Value = "Итоги";
            int currow = 4;
            var p = Class1.context.Zakaz.ToList();
            foreach (var item in p)
            {
                s.Cells[currow, 1].Value = item.id_zakaza;
                s.Cells[currow, 2].Value = item.Book.Autor;
                s.Cells[currow, 3].Value = item.Book.Name;
                s.Cells[currow, 4].Value = item.data_zakaza;
                s.Cells[currow, 5].Value = item.Book.god_izdania;
                s.Cells[currow, 6].Value = item.Book.Price;
                s.Cells[currow, 7].Value = item.Sotrudniki.familia;
                s.Cells[currow, 8].Value = item.Pokupateli.familia;
                s.Cells[currow, 9].Value = item.Book.Price * item.id_zakaza;
                currow++;
            }
            s.Columns.AutoFit();
            Excel.Range borderRange = s.Range["A3:I13"];
            borderRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            borderRange.Borders.Weight = Excel.XlBorderWeight.xlThin;
        }



        private void poiski_Click(object sender, RoutedEventArgs e)
        {
            Excel.Application app = new Excel.Application
            {
                Visible = true,
                SheetsInNewWorkbook = 1
            };
            Excel.Workbook workBook = app.Workbooks.Add(Type.Missing);
            app.DisplayAlerts = false;
            Excel.Worksheet s = (Excel.Worksheet)app.Worksheets.get_Item(1);
            s.Name = "Отчёт на тему \"Обобщение\"";
            Excel.Range r = s.get_Range("A1");
            r.Font.Bold = true;
            r.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
            r.HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter;
            s.Cells[1, 1].Value = "Отчёт на тему\"Обобщение\"";
            Range r1 = s.Cells[1, 1];
            Range r2 = s.Cells[1, 10];
            Range Vr = (Range)s.get_Range(r1, r2);
            Vr.Merge();
            Excel.Range zvan = s.get_Range("A3", "J3");
            zvan.Font.Bold = true;
            zvan.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;
            zvan.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
            zvan.Rows.RowHeight = 25;
            s.Cells[3, 1].Value = "Номер сотрудника";
            s.Cells[3, 2].Value = "Фамилия";
            s.Cells[3, 3].Value = "Имя";
            s.Cells[3, 4].Value = "Отчество";
            s.Cells[3, 5].Value = "Адрес";
            s.Cells[3, 6].Value = "Дата рождения";
            s.Cells[3, 7].Value = "Номер телефона";
            s.Cells[3, 8].Value = "Дата прихода на роботу";
            s.Cells[3, 9].Value = "Номер сотрудника";
            int currow = 4;
            var p = Class1.context.Sotrudniki.ToList();
            foreach (var item in p)
            {
                s.Cells[currow, 1].Value = item.id_sotr;
                s.Cells[currow, 2].Value = item.familia;
                s.Cells[currow, 3].Value = item.name;
                s.Cells[currow, 4].Value = item.otcestvo;
                s.Cells[currow, 5].Value = item.adress;
                s.Cells[currow, 6].Value = item.data_rojdenia;
                s.Cells[currow, 7].Value = item.numder_phone;
                currow++;
            }
            s.Columns.AutoFit();
            Excel.Range borderRange = s.Range["A3:I13"];
            borderRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            borderRange.Borders.Weight = Excel.XlBorderWeight.xlThin;
        }
    }
}
