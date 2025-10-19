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
    /// Логика взаимодействия для Registration_Soisc.xaml
    /// </summary>
    public partial class Registration_Soisc : Window
    {
        public Registration_Soisc()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using (Entities db = new Entities())
            {
                if (string.IsNullOrEmpty(LastName.Text) | string.IsNullOrEmpty(Name.Text) | string.IsNullOrEmpty(PhoneNumber.Text) | string.IsNullOrEmpty(Rabota.Text) | string.IsNullOrEmpty(Age.Text) | string.IsNullOrEmpty(Country.Text) | string.IsNullOrEmpty(Languages.Text) | string.IsNullOrEmpty(Login.Text) | string.IsNullOrEmpty(Password.Text) | string.IsNullOrEmpty(Skills.Text) | string.IsNullOrEmpty(Opit.Text))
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
                        Soiscatel person = new Soiscatel();
                        user.User_Login = Login.Text;
                        user.User_Password = Password.Text;
                        user.User_Role = "Соискатель";
                        db.Users.Add(user);
                        db.SaveChanges();
                        List<Users> user_id = (from us in db.Users where Login.Text == us.User_Login select us).ToList();
                        person.Soiscatel_Name = Name.Text;
                        person.Soiscatel_LastName = LastName.Text;
                        person.Soiscatel_MidleName = MidleName.Text;
                        person.Soiscatel_PhoneNubmer = PhoneNumber.Text;
                        person.Soicatel_Role = Rabota.Text;
                        person.Soiscatel_Age = Age.Text;
                        person.Soiscatel_Grashdanstvo = Country.Text;
                        person.Soiscatel_Adress = Adress.Text;
                        person.Soiscatel_PayWait = Zarplata.Text;
                        person.Soiscatel_Languages = Languages.Text;
                        person.Soiscatel_Learns = Obrazovanie.Text;
                        person.Soiscatel_Skills = Skills.Text;
                        person.Soiscatel_WorkExpiriense = Opit.Text;
                        person.User_Id = user_id[0].User_Id;
                        db.Soiscatel.Add(person);
                        db.SaveChanges();
                        MessageBox.Show("Регистрация завершена!");
                        this.Close();
                    }
                }
            }
        }
    }
}
