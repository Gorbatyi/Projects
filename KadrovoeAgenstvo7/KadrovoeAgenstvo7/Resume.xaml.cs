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
    /// Логика взаимодействия для Resume.xaml
    /// </summary>
    public partial class Resume : Window
    {
        public void refresh()
        {
            using (Entities db = new Entities())
            {
                List<Soiscatel> refresh = (from us in db.Soiscatel where Globals.USER_ID == us.User_Id select us).ToList();
                Name.Text = refresh[0].Soiscatel_Name;
                LastName.Text = refresh[0].Soiscatel_LastName;
                MidleName.Text = refresh[0].Soiscatel_MidleName;
                PhoneNumber.Text = refresh[0].Soiscatel_PhoneNubmer;
                Rabota.Text = refresh[0].Soicatel_Role;
                Age.Text = refresh[0].Soiscatel_Age;
                Country.Text = refresh[0].Soiscatel_Grashdanstvo;
                Adress.Text = refresh[0].Soiscatel_Adress;
                Zarplata.Text = refresh[0].Soiscatel_PayWait;
                Languages.Text = refresh[0].Soiscatel_Languages;
                Obrazovanie.Text = refresh[0].Soiscatel_Learns;
                Skills.Text = refresh[0].Soiscatel_Skills;
                Opit.Text = refresh[0].Soiscatel_WorkExpiriense;
            }
        }

        public Resume()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Изменить
        {
            btn1.Visibility = Visibility.Visible;
            Name.IsReadOnly = false;
            LastName.IsReadOnly = false;
            MidleName.IsReadOnly = false;
            PhoneNumber.IsReadOnly = false;
            Rabota.IsReadOnly = false;
            Age.IsReadOnly = false;
            Country.IsReadOnly = false;
            Adress.IsReadOnly = false;
            Zarplata.IsReadOnly = false;
            Languages.IsReadOnly = false;
            Obrazovanie.IsReadOnly = false;
            Skills.IsReadOnly = false;
            Opit.IsReadOnly = false;
        }
        private void btn1_Click(object sender, RoutedEventArgs e)//Сохранить изменения
        {
            using (Entities db = new Entities())
            {
                
                if (string.IsNullOrEmpty(LastName.Text) | string.IsNullOrEmpty(Name.Text) | string.IsNullOrEmpty(PhoneNumber.Text) | string.IsNullOrEmpty(Rabota.Text) | string.IsNullOrEmpty(Age.Text) | string.IsNullOrEmpty(Country.Text) | string.IsNullOrEmpty(Languages.Text) | string.IsNullOrEmpty(Skills.Text) | string.IsNullOrEmpty(Opit.Text))
                {
                    MessageBox.Show("Все поля с * должны быть заполнены!");
                }
                else
                {
                    List<Soiscatel> refresh = (from us in db.Soiscatel where Globals.USER_ID == us.User_Id select us).ToList();
                    int id = refresh[0].Soiscatel_Id;
                    Soiscatel person = db.Soiscatel.Find(id);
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
                    db.SaveChanges();
                    btn1.Visibility = Visibility.Hidden;
                    Name.IsReadOnly = true;
                    LastName.IsReadOnly = true;
                    MidleName.IsReadOnly = true;
                    PhoneNumber.IsReadOnly = true;
                    Rabota.IsReadOnly = true;
                    Age.IsReadOnly = true;
                    Country.IsReadOnly = true;
                    Adress.IsReadOnly = true;
                    Zarplata.IsReadOnly = true;
                    Languages.IsReadOnly = true;
                    Obrazovanie.IsReadOnly = true;
                    Skills.IsReadOnly = true;
                    Opit.IsReadOnly = true;


                    MessageBox.Show("Изменения внесены!");
                }
            }
        }

            private void Button_Click_1(object sender, RoutedEventArgs e)//Назад
            {
                this.Close();
            }
        }
    }

