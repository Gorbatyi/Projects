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
    /// Логика взаимодействия для Order_Create.xaml
    /// </summary>
    public partial class Order_Create : Window
    {
        public Order_Create()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Подать заявку
        {
            using(Entities db = new Entities())
            {
                if (string.IsNullOrEmpty(Ustroistvo_Name.Text) | string.IsNullOrEmpty(Opisanie.Text))
                {
                    MessageBox.Show("Все поля должны быть заполнены!");
                }
                else
                {
                    Order order = new Order();
                    List<Orders> orders = (from us in db.Orders where us.User_Id == Globals.USER_ID select us).ToList();
                    if (orders.Count != 0)
                    {
                        order.Orders_Id = orders[0].Orders_Id;
                        order.Order_Name = Ustroistvo_Name.Text;
                        order.Order_Status = "В обработке";
                        order.Order_Opisanie = Opisanie.Text;
                        db.Order.Add(order);
                        db.SaveChanges();
                        Chats chats = new Chats();
                        int id = orders[0].Orders_Id;
                        List<Order> orders1 = (from us in db.Order where us.Orders_Id == id & us.Order_Name == Ustroistvo_Name.Text & us.Order_Status == "В обработке" & us.Order_Opisanie == Opisanie.Text  select us).ToList();
                        chats.Order_Id = orders1[0].Order_Id;
                        db.Chats.Add(chats);
                        db.SaveChanges();
                        MessageBox.Show("Заявка успешно создана!");

                        this.Close();
                    }
                    else
                    {
                        Orders new_orders = new Orders();
                        new_orders.User_Id = Globals.USER_ID;
                        db.Orders.Add(new_orders);
                        db.SaveChanges();
                        List<Orders> ordders = (from us in db.Orders where us.User_Id == Globals.USER_ID select us).ToList();
                        order.Orders_Id = ordders[0].Orders_Id;
                        order.Order_Name = Ustroistvo_Name.Text;
                        order.Order_Status = "В обработке";
                        order.Order_Opisanie = Opisanie.Text;
                        db.Order.Add(order);
                        db.SaveChanges();
                        Chats chats = new Chats();
                        int id = ordders[0].Orders_Id;
                        List<Order> orders1 = (from us in db.Order where us.Orders_Id == id & us.Order_Name == Ustroistvo_Name.Text & us.Order_Status == "В обработке" & us.Order_Opisanie == Opisanie.Text select us).ToList();
                        chats.Order_Id = orders1[0].Order_Id;
                        db.Chats.Add(chats);
                        db.SaveChanges();
                        MessageBox.Show("Заявка успешно создана!");

                        this.Close();
                    }
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
