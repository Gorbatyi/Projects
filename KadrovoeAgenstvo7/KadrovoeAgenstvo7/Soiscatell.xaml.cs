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
using System.Windows.Shapes;

namespace KadrovoeAgenstvo7
{
    /// <summary>
    /// Логика взаимодействия для Soiscatell.xaml
    /// </summary>
    public partial class Soiscatell : Window
    {
        public void refresh()
        {
            using (Entities db = new Entities())
            {
                List<Order> refresh = (from us in db.Order select us).ToList();
                Res.ItemsSource = refresh;
                colvo_vakansiy.Content = refresh.Count();
            }
        }

        public Soiscatell()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Чаты
        {
            Chatts chats = new Chatts();
            chats.ShowDialog();
        }
        private void Button_Order(object sender, RoutedEventArgs e)//Просмотр офера
        {
            var rowItem = (sender as Button).DataContext as Order;
            Globals.ORDER_ID = rowItem.Order_Id;
            Order_Visibility order_Visibility = new Order_Visibility();
            order_Visibility.ShowDialog();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Резюме
        {
            Resume resume = new Resume();
            resume.ShowDialog();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)//Назад
        {
            MainWindow back = new MainWindow();
            back.Show();
            this.Close();
        }
    }
}
