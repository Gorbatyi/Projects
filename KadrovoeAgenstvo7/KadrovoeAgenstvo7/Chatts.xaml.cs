using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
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
    /// Логика взаимодействия для Chatts.xaml
    /// </summary>
    public partial class Chatts : Window
    {
        public void refresh()
        {
            using(Entities db = new Entities())
            {
                List<Robotodatel> robo = (from us in db.Robotodatel where us.User_Id == Globals.USER_ID select us).ToList();
                List<Soiscatel> soisc = (from us in db.Soiscatel where us.User_Id == Globals.USER_ID select us).ToList();
                if(robo.Count != 0)
                {
                    int id = robo[0].Robotodatel_Id;
                    List<Chats> chats = (from us in db.Chats where us.Robotodatel_Id == id select us).ToList();
                    Res.ItemsSource = chats;
                }
                else if (soisc.Count != 0)
                {
                    int id = soisc[0].Soiscatel_Id;
                    List<Chats> chats = (from us in db.Chats where us.Soiscatel_Id == id select us).ToList();
                    Res.ItemsSource = chats;
                }
            }
        }
        public Chatts()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Назад
        {
            this.Close();
        }
        private void Button_Redactor(object sender, RoutedEventArgs e)//Перейти в чат
        {
            var rowItem = (sender as Button).DataContext as Chats;
            Globals.CHATS_ID = rowItem.Chats_Id;
            Chatt next = new Chatt();
            next.ShowDialog();
        }
    }
}
