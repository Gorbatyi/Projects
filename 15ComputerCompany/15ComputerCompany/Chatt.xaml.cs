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
    /// Логика взаимодействия для Chatt.xaml
    /// </summary>
    public partial class Chatt : Window
    {
        public void refresh()
        {
            using (Entities db = new Entities())
            {
                List<Chats> chats = (from us in db.Chats where us.Order_Id == Globals.ORDER_ID select us).ToList();
                int id = chats[0].Chats_Id;
                List<Chat> refresh = (from us in db.Chat where us.Chats_Id == id select us ).ToList();
                Res.ItemsSource = refresh;
            }
        }
        public Chatt()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Отправить сообщение
        {
            using (Entities db = new Entities())
            {
                List<Users> user = (from us in db.Users where us.User_Id == Globals.USER_ID select us).ToList();
                List<Chats> chats = (from us in db.Chats where us.Order_Id == Globals.ORDER_ID select us).ToList();
                int id = chats[0].Chats_Id;
                string role = user[0].User_Role;
                if (string.IsNullOrEmpty(Message.Text))
                {

                }
                else
                {
                    if (role == "Пользователь")
                    {
                        Chat chat = new Chat();
                        chat.Chats_Id = id;
                        chat.Chat_Message_2 = Message.Text;
                        db.Chat.Add(chat);
                        db.SaveChanges();
                        refresh();
                    }
                    else if (role == "Администратор")
                    {
                        Chat chat = new Chat();
                        chat.Chats_Id = id;
                        chat.Chat_Message_1 = Message.Text;
                        db.Chat.Add(chat);
                        db.SaveChanges();
                        refresh();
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
