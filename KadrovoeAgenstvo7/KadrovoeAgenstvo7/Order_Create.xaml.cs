using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
    /// Логика взаимодействия для Order_Create.xaml
    /// </summary>
    public partial class Order_Create : Window
    {
        public void refresh()
        {
            using (Entities db = new Entities())
            {
                List<Robotodatel> robo = (from us in db.Robotodatel where us.User_Id == Globals.USER_ID select us).ToList();
                CompanyName.Content = robo[0].Robotodatel_CompanyName;
                CompanyEmail.Content = robo[0].Robotodatel_Email;
                CompanyTelephone.Content = robo[0].Robotodatel_PhoneNubmer;
                if (Globals.SIGNAL == "Добавить")
                {
                    Save.Content = Globals.SIGNAL;
                }
                else if (Globals.SIGNAL == "Редактировать")
                {
                    Save.Content = "Сохранить изменения";
                    List<Order> add = (from us in db.Order where us.Order_Id == Globals.ORDER_ID select us).ToList();
                    Dolshnost.Text = add[0].Order_Name;
                    PayDay.Text = add[0].Order_PayDay;
                    City.Text = add[0].Order_City;
                    Opisanie.Text = add[0].Order_Opisanie;
                }
            }
        }
        public Order_Create()
        {
            InitializeComponent();
            refresh();
        }

        private void Save_Click(object sender, RoutedEventArgs e)//Кнопка
        {
            using (Entities db = new Entities())
            {
                if (Save.Content == "Добавить")
                {
                    Order add = new Order();
                    Orders check = new Orders();
                    List<Robotodatel> robo = (from us in db.Robotodatel where us.User_Id == Globals.USER_ID select us).ToList();
                    int id = robo[0].Robotodatel_Id;
                    List<Orders> test = (from us in db.Orders where id == us.Robotodatel_Id  select us ).ToList();
                    if (test.Count != 0)
                    {
                        add.Orders_Id = test[0].Orders_Id;
                        add.Order_Name = Dolshnost.Text;
                        add.Order_Creator = Convert.ToString(CompanyName.Content);
                        add.Order_PayDay = PayDay.Text;
                        add.Order_Telephone = Convert.ToString(CompanyTelephone.Content);
                        add.Order_Email = Convert.ToString(CompanyEmail.Content);
                        add.Order_City = City.Text;
                        add.Order_Opisanie = Opisanie.Text;
                        db.Order.Add(add);
                        db.SaveChanges();
                        MessageBox.Show("Добавление прошло успешно!");
                    }
                    else
                    {
                        check.Robotodatel_Id = robo[0].Robotodatel_Id;
                        db.Orders.Add(check);
                        db.SaveChanges();
                        List<Orders> tes = (from us in db.Orders where us.Robotodatel_Id == id select us).ToList();
                        add.Orders_Id = tes[0].Orders_Id;
                        add.Order_Name = Dolshnost.Text;
                        add.Order_Creator = Convert.ToString(CompanyName.Content);
                        add.Order_PayDay = PayDay.Text;
                        add.Order_Telephone = Convert.ToString(CompanyTelephone.Content);
                        add.Order_Email = Convert.ToString(CompanyEmail.Content);
                        add.Order_City = City.Text;
                        add.Order_Opisanie = Opisanie.Text;
                        db.Order.Add(add);
                        db.SaveChanges();
                        MessageBox.Show("Добавление прошло успешно!");
                    }
                }
                else if (Save.Content == "Сохранить изменения")
                {
                    Order entity = db.Order.Find(Globals.ORDER_ID);
                    entity.Order_Name = Dolshnost.Text;
                    entity.Order_PayDay = PayDay.Text;
                    entity.Order_City= City.Text;
                    entity.Order_Opisanie= Opisanie.Text;

                    db.SaveChanges();
                    MessageBox.Show("Изменение успешно завершено!");
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Назад
        {
            Company back = new Company();
            back.Show();
            this.Close();
        }
    }
}
