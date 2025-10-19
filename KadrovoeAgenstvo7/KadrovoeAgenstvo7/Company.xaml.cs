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
    /// Логика взаимодействия для Company.xaml
    /// </summary>
    public partial class Company : Window
    {
        public void refresh()
        {
            using(Entities db = new Entities())
            {
                    
                    List<Robotodatel> check = (from us in db.Robotodatel where us.User_Id == Globals.USER_ID select us).ToList();
                     int id = check[0].Robotodatel_Id;
                    
                    
                    List<Orders> orders = (from us in db.Orders where us.Robotodatel_Id == id select us).ToList();
                    int orders_id = orders[0].Orders_Id;
                    List<Order> refresh = (from us in db.Order where us.Orders_Id == orders_id select us).ToList();
                    Res.ItemsSource = refresh;
                
            }
        }
       
        public Company()
        {
            InitializeComponent();
            refresh();
        }



        private void Button_Click(object sender, RoutedEventArgs e)//Добавить
        {
            Globals.SIGNAL = "Добавить";
            Order_Create create = new Order_Create();
            create.Show();
            this.Close();
            
        }
        private void Button_Redactor(object sender, RoutedEventArgs e)//Редактировать
        {
            Globals.SIGNAL = "Редактировать";
            var rowItem = (sender as Button).DataContext as Order;
            Globals.ORDER_ID = rowItem.Order_Id;
            Order_Create create= new Order_Create();
            create.Show();
            this.Close();
        }
        private void Button_Smotr(object sender, RoutedEventArgs e)//Посмотреть
        {
            var rowItem = (sender as Button).DataContext as Order;
            Globals.ORDER_ID = rowItem.Order_Id;
            Order_Visibility order_Visibility = new Order_Visibility();
            order_Visibility.ShowDialog();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Назад
        {
            MainWindow back = new MainWindow();
            back.Show();
            this.Close();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)//Компания
        {
            Company_Provile data = new Company_Provile();
            data.Show();
            this.Close();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)//Чаты
        {
            Chatts chatts = new Chatts();
            chatts.ShowDialog();
        }
    }
}
