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
    /// Логика взаимодействия для Profile.xaml
    /// </summary>
    public partial class Profile : Window
    {
        public void refresh()
        {
            using(Entities db = new Entities())
            {
                List<Users> refresh = (from us in db.Users where us.User_Id == Globals.USER_ID select us).ToList();
                Name.Text = refresh[0].User_Name;
                LastName.Text = refresh[0].User_LastName;
                MidleName.Text = refresh[0].User_MidleName;
                PhoneNumber.Text = refresh[0].User_PhoneNumber;
            }
        }
        public Profile()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Изменить
        {
            Save.Visibility = Visibility.Visible;
            Name.IsReadOnly = false;
            LastName.IsReadOnly = false;
            MidleName.IsReadOnly = false;
            PhoneNumber.IsReadOnly = false;
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)//Сохранить изменения
        {
            using (Entities db = new Entities())
            {
                if (string.IsNullOrEmpty(Name.Text) | string.IsNullOrEmpty(LastName.Text) | string.IsNullOrEmpty(PhoneNumber.Text))
                {
                    MessageBox.Show("Все полня должны быть заполнены!");
                }
                else
                {
                    Users users = db.Users.Find(Globals.USER_ID);
                    users.User_Name = Name.Text;
                    users.User_LastName = LastName.Text;
                    users.User_MidleName = MidleName.Text;
                    users.User_PhoneNumber = PhoneNumber.Text;
                    db.SaveChanges();
                    MessageBox.Show("Изменения внесены успешно!");
                    refresh();
                    Save.Visibility = Visibility.Hidden;
                    Name.IsReadOnly = true;
                    LastName.IsReadOnly = true;
                    MidleName.IsReadOnly = true;
                    PhoneNumber.IsReadOnly = true;
                }
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)//Назад
        {
            this.Close();
        }
    }
}
