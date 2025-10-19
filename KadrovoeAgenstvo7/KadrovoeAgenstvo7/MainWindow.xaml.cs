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

namespace KadrovoeAgenstvo7
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    /// 
    public static class Globals
    {
        public static int USER_ID { get; set; }
        public static string SIGNAL { get; set; }
        public static int ORDER_ID { get; set; }
        public static int CHATS_ID { get; set; }
    }

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Регистрация
        {
            Registration reg = new Registration();
            reg.ShowDialog();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Вход
        {
            using (Entities db = new Entities())
            {
                List<Users> log = (from us in db.Users where Logi.Text == us.User_Login & Pass.Password == us.User_Password select us).ToList();
                if (log.Count > 0 )
                {
                    Globals.USER_ID = log[0].User_Id;
                    if (log[0].User_Role == "Соискатель")
                    {
                        Soiscatell soiscatell = new Soiscatell();
                        soiscatell.Show();
                        this.Close();
                    }
                    else if (log[0].User_Role == "Работодатель")
                    {
                        Company company = new Company();
                        company.Show();
                        this.Close();
                    }
                   
                }
                else
                {
                    MessageBox.Show("Ошибка ввода данных!");
                }
            }
        }
    }
}
