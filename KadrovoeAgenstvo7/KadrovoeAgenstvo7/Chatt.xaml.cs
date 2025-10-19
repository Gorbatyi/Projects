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
    /// Логика взаимодействия для Chat.xaml
    /// </summary>
    public partial class Chatt : Window
    {
        public void refresh()
        {
            using (Entities db = new Entities())
            {
                List<Robotodatel> robo = (from us in db.Robotodatel where us.User_Id == Globals.USER_ID select us).ToList();
                List<Soiscatel> soisc = (from us in db.Soiscatel where us.User_Id == Globals.USER_ID select us).ToList();
                string chat_name = "";

                if (robo.Count != 0)
                {
                    List<Chats> chats = (from us in db.Chats where us.Chats_Id == Globals.CHATS_ID select us).ToList();
                    int id_1 = chats[0].Soiscatel_Id;
                    List<Soiscatel> soiss = (from us in db.Soiscatel where us.Soiscatel_Id == id_1 select us).ToList();
                    chat_name = soiss[0].Soiscatel_Name + " " + soiss[0].Soiscatel_LastName;
                }
                else if (soisc.Count != 0)
                {
                    List<Chats> chats = (from us in db.Chats where us.Chats_Id == Globals.CHATS_ID select us).ToList();
                    int id_2 = chats[0].Robotodatel_Id;
                    List<Robotodatel> robot = (from us in db.Robotodatel where us.Robotodatel_Id == id_2 select us).ToList();
                    chat_name = robot[0].Robotodatel_CompanyName;
                }
                Comp_Name.Content = chat_name;
                List<Chat> refresh = (from us in db.Chat where us.Chats_Id == Globals.CHATS_ID select us).ToList();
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
                List<Robotodatel> robo = (from us in db.Robotodatel where us.User_Id == Globals.USER_ID select us).ToList();
                List<Soiscatel> soisc = (from us in db.Soiscatel where us.User_Id == Globals.USER_ID select us).ToList();
                if (string.IsNullOrEmpty(Message.Text))
                {
                }
                else
                {
                    Chat message = new Chat();
                    if (robo.Count != 0)
                    {
                        message.Chat_Robo = Message.Text;
                        message.Chats_Id = Globals.CHATS_ID;
                        db.Chat.Add(message);
                        db.SaveChanges();
                    }
                    else if (soisc.Count != 0)
                    {
                        message.Chat_Soisc = Message.Text;
                        message.Chats_Id = Globals.CHATS_ID;
                        db.Chat.Add(message);
                        db.SaveChanges();
                    }
                }
            }
            refresh();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Назад
        {
            this.Close();
        }
    }
}

