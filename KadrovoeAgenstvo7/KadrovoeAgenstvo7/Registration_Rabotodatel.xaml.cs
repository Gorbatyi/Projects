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
    /// Логика взаимодействия для Registration_Rabotodatel.xaml
    /// </summary>
    public partial class Registration_Rabotodatel : Window
    {
        public Registration_Rabotodatel()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using (Entities db = new Entities())
            {
                if (string.IsNullOrEmpty(CompanyName.Text) | string.IsNullOrEmpty(Telephone.Text) | string.IsNullOrEmpty(UrAdress.Text) | string.IsNullOrEmpty(Email.Text) | string.IsNullOrEmpty(Ogrn.Text) | string.IsNullOrEmpty(Deatelnost.Text) | string.IsNullOrEmpty(Login.Text) | string.IsNullOrEmpty(Password.Text) | string.IsNullOrEmpty(HowDoYouDo.Text) | string.IsNullOrEmpty(INN.Text)) 
                {
                    MessageBox.Show("Все поля с * должны быть заполнены!");
                }
                else
                {
                    List<Users> check = (from us in db.Users where Login.Text == us.User_Login select us).ToList();
                    if (check.Count > 0)
                    {
                        MessageBox.Show("Пользователь с таким логином уже зарегистрирован!");
                    }
                    else
                    {
                        Users user = new Users();
                        Robotodatel person = new Robotodatel();
                        user.User_Login = Login.Text;
                        user.User_Password = Password.Text;
                        user.User_Role = "Работодатель";
                        db.Users.Add(user);
                        db.SaveChanges();
                        List<Users> user_id = (from us in db.Users where Login.Text == us.User_Login select us).ToList();
                        person.Robotodatel_CompanyName = CompanyName.Text;
                        person.Robotodatel_PhoneNubmer = Telephone.Text;
                        person.Robotodatel_YurAdress = UrAdress.Text;
                        person.Robotodatel_Email = Email.Text;
                        person.Robotodatel_Ogrn = Ogrn.Text;
                        person.Robotodatel_VidDeatelnosti = Deatelnost.Text;
                        person.Robotodatel_ChtoDelaet = HowDoYouDo.Text;
                        person.Robotodatel_INN = INN.Text;
                        person.User_Id = user_id[0].User_Id;
                        db.Robotodatel.Add(person);
                        db.SaveChanges();
                        MessageBox.Show("Регистрация завершена!");
                        this.Close();
                    }
                }
            }
        }
    }
}
