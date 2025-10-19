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

namespace WPFDemoTestApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Вход
        {

            using (DemoTestEntities1 db = new DemoTestEntities1())//Добавление бд
            {

                List<Users> users = (from us in db.Users where us.Login == LoginPole.Text & us.Password == PasswordPole.Password select us).ToList();//Авторизация смотреть д.м.1
                //Д.М.1
                //Разберем подробней, начнем с ()
                //Важно запомнить from / in / where / select
                //from  - создается структура "только для этого запроса"
                //in - из чего, в нашем случае db - бд, Users  - Таблица
                //where - условие, где проверяется логин и поле полученные из бд на соответствие введенных пользователем данных

                if(users.Count != 0) //Если в списке есть хоть что-то
                {
                    if (users[0].Role == "Администратор")//Если полученная роль Администратор
                    {
                        MessageBox.Show("Вы вошли как администратор");
                        Administrator Window = new Administrator(); //Объявляем о использовании класса с названием окна, в нашем случае окно называется Administrator, поэтому класс так и называется соответственно
                        //Смотрите различия между окнами, они разные
                        Window.Show();
                        this.Close();
                    }
                    else if (users[0].Role == "Пользователь")//Если полученная роль Пользователь
                    {
                        MessageBox.Show("Вы вошли как пользователь");
                        Klient Window = new Klient();//Аналогично как и с администратором
                        Window.Show();
                        this.Close();
                    }
                    else if (users[0].Role == "Модератор")//Если полученная роль Модератор
                    {
                        MessageBox.Show("Вы вошли как модератор");
                        Moderator Window = new Moderator();//Аналогично как и с клиентом 
                        Window.Show();
                        this.Close();
                    }
                }
                else//Возникает в том случае если в полученном списке ничего нет
                {
                    MessageBox.Show("Ошибка ввода данных");
                }

            }

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Рега
        {
            Gost gos = new Gost();
            gos.Show();
            this.Close();
        }
    }
}
