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
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Window
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Зарегестрироваться
        {
            using (Entities db = new Entities())
            {
                if (string.IsNullOrEmpty(Name.Text) | string.IsNullOrEmpty(LastName.Text) | string.IsNullOrEmpty(Login.Text) | string.IsNullOrEmpty(PhoneNumber.Text) | string.IsNullOrEmpty(Password.Text)) 
                {
                    MessageBox.Show("Все поля должны быть заполнены!");
                }
                else
                {
                    List<Users> check = (from us in db.Users where us.User_Login == Login.Text select us).ToList();
                    if(check.Count != 0 ) 
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует!");
                    }
                    else
                    {
                        Users new_user = new Users();
                        new_user.User_Name = Name.Text;
                        new_user.User_LastName = LastName.Text;
                        new_user.User_MidleName = MidleName.Text;
                        new_user.User_PhoneNumber = PhoneNumber.Text;
                        new_user.User_Login = Login.Text;
                        new_user.User_Password = Password.Text;
                        new_user.User_Role = "Пользователь";
                        db.Users.Add(new_user);
                        db.SaveChanges();
                        MessageBox.Show("Регистрация успешно завершена!");
                        this.Close();
                    }
                }
            }
        }
    }
}
