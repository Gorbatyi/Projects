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
    /// Логика взаимодействия для User.xaml
    /// </summary>
    public partial class User : Window
    {
        public User()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Назад
        {
            MainWindow back = new MainWindow();
            back.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Профиль
        {
            Profile profile = new Profile();
            profile.ShowDialog();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)//Создать заявку
        {
            Order_Create order_Create = new Order_Create();
            order_Create.ShowDialog();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)//Список заявок
        {
            Orders_Spisoc orders_Spisoc = new Orders_Spisoc();
            orders_Spisoc.ShowDialog();
        }
    }
}
