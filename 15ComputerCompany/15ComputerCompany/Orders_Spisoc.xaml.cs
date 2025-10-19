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

namespace _15ComputerCompany
{
    /// <summary>
    /// Логика взаимодействия для Orders_Spisoc.xaml
    /// </summary>
    public partial class Orders_Spisoc : Window
    {
        public void refresh()
        {
            using(Entities db = new Entities())
            {
                List<Orders> orders = (from us in db.Orders where us.User_Id == Globals.USER_ID select us).ToList();
                int id = orders[0].Orders_Id;
                List<Order> order = (from us in db.Order where us.Orders_Id == id select us).ToList();
                Res.ItemsSource = order;
            }
        }

        public Orders_Spisoc()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Назад
        {
            this.Close();
        }
        private void Button_Prosmotr(object sender, RoutedEventArgs e)//Просмотр
        {
            var rowItem = (sender as Button).DataContext as Order;
            Globals.ORDER_ID = rowItem.Order_Id;
            Order_Smotr order_Smotr = new Order_Smotr();
            order_Smotr.ShowDialog();
            
        }
        private void Button_Chat(object sender, RoutedEventArgs e)//Чат
        {
            var rowItem = (sender as Button).DataContext as Order;
            Globals.ORDER_ID = rowItem.Order_Id;
            Chatt chat = new Chatt();
            chat.ShowDialog();

        }
        private void Button_Del(object sender, RoutedEventArgs e)//Удалить
        {
            var rowItem = (sender as Button).DataContext as Order;
            int id = rowItem.Order_Id;
            using(Entities db = new Entities())
            {
                var del = db.Order.First(x=>x.Order_Id == id);
                db.Order.Remove(del);
                db.SaveChanges();
                refresh();
            }

        }
    }
}
