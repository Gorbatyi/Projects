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

namespace _15ComputerCompany
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    /// 
    public static class Globals
    {
        public static int USER_ID { get; set;}
        public static int ORDER_ID { get; set; }
    }

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Войти
        {
            using(Entities db = new Entities())
            {
                List<Users> users = (from us in db.Users where us.User_Password == Pass.Password & us.User_Login == Login.Text select us).ToList();
                if(users.Count != 0)
                {
                    if (users[0].User_Role == "Пользователь")
                    {
                        Globals.USER_ID = users[0].User_Id;
                        User user = new User();
                        user.Show();
                        this.Close();
                    }
                    else if (users[0].User_Role == "Администратор")
                    {
                        Globals.USER_ID = users[0].User_Id;
                        Administrator administrator = new Administrator();
                        administrator.Show();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Ошибка ввода данных!");
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Регистрация
        {
            Registration registration = new Registration();
            registration.ShowDialog();
        }
    }
}
