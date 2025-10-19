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
    /// Логика взаимодействия для Order_Visibility.xaml
    /// </summary>
    public partial class Order_Visibility : Window
    {
        public void refresh()
        {
            using (Entities db = new Entities())
            {
                List<Order> add = (from us in db.Order where us.Order_Id == Globals.ORDER_ID select us).ToList();
                Dolshnost.Content = add[0].Order_Name;
                CompanyName.Content = add[0].Order_Creator;
                PayDay.Content = add[0].Order_PayDay;
                City.Content = add[0].Order_City;
                Opisanie.Text = add[0].Order_Opisanie;
                CompanyEmail.Content = add[0].Order_Email;
                CompanyTelephone.Content = add[0].Order_Telephone;
            }
        }
        public Order_Visibility()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Отозваться
        {
            using (Entities db = new Entities()) 
            {
                List<Users> users = (from us in db.Users where us.User_Id == Globals.USER_ID select us).ToList();
                if (users[0].User_Role == "Соискатель")
                {
                    Chats chats = new Chats();
                    List<Soiscatel> soiscatels = (from us in db.Soiscatel where us.User_Id == Globals.USER_ID select us).ToList();
                    List<Order> search_1 = (from us in db.Order where us.Order_Id == Globals.ORDER_ID select us).ToList();
                    int id = search_1[0].Orders_Id;
                    List<Orders> search_2 = (from us in db.Orders where us.Orders_Id == id select us).ToList();
                    int soisc = soiscatels[0].Soiscatel_Id;
                    int robo = search_2[0].Robotodatel_Id;
                    List<Chats> check = (from us in db.Chats where us.Soiscatel_Id == soisc & us.Robotodatel_Id == robo  select us).ToList();
                    if (check.Count != 0)
                    {
                        MessageBox.Show("Вы уже отозвались!");
                    }
                    else
                    {
                        chats.Soiscatel_Id = soisc;
                        chats.Robotodatel_Id = robo;
                        chats.Chats_Name = Convert.ToString(CompanyName.Content) + " " + Convert.ToString(soiscatels[0].Soiscatel_Id);
                        db.Chats.Add(chats);
                        db.SaveChanges();
                        MessageBox.Show("Чат успешно созднан!");
                    }
                }
                
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Назад
        {
            this.Close();
        }
    }
}
