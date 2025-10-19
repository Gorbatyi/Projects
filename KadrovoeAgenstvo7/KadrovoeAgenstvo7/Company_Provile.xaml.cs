using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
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
    /// Логика взаимодействия для Company_Provile.xaml
    /// </summary>
    public partial class Company_Provile : Window
    {
        public void refresh()
        {
            using (Entities db = new Entities()) 
            {
                List<Robotodatel> refresh = (from us in db.Robotodatel where us.User_Id == Globals.USER_ID select us).ToList();
                Email.Text = refresh[0].Robotodatel_Email;
                CompanyName.Text = refresh[0].Robotodatel_CompanyName;
                Telephone.Text = refresh[0].Robotodatel_PhoneNubmer;
                UrAdress.Text = refresh[0].Robotodatel_YurAdress;
                Ogrn.Text = refresh[0].Robotodatel_Ogrn;
                Deatelnost.Text = refresh[0].Robotodatel_VidDeatelnosti;
                HowDoYouDo.Text = refresh[0].Robotodatel_ChtoDelaet;
                INN.Text = refresh[0].Robotodatel_INN;
            }
        }
        public Company_Provile()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Изменить
        {
            BtnSave.Visibility = Visibility.Visible;
            Email.IsReadOnly = false;
            CompanyName.IsReadOnly = false;
            Telephone.IsReadOnly = false;
            UrAdress.IsReadOnly = false;
            Ogrn.IsReadOnly = false;
            Deatelnost.IsReadOnly = false;
            HowDoYouDo.IsReadOnly = false;
            INN.IsReadOnly = false;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Назад
        {
            Company back = new Company();
            back.Show();
            this.Close();
        }
        private void Button_Save(object sender, RoutedEventArgs e)//Сохранить
        {
            using(Entities db = new Entities())
            {
                if (string.IsNullOrEmpty(CompanyName.Text) | string.IsNullOrEmpty(Telephone.Text) | string.IsNullOrEmpty(UrAdress.Text) | string.IsNullOrEmpty(Email.Text) | string.IsNullOrEmpty(Ogrn.Text) | string.IsNullOrEmpty(Deatelnost.Text) | string.IsNullOrEmpty(HowDoYouDo.Text) | string.IsNullOrEmpty(INN.Text))
                {
                    MessageBox.Show("Все поля с * должны быть заполнены!");
                }
                else
                {
                    List<Robotodatel> check = (from us in db.Robotodatel where us.User_Id == Globals.USER_ID select us).ToList();
                    Robotodatel save_changes = db.Robotodatel.Find(check[0].Robotodatel_Id);
                    save_changes.Robotodatel_CompanyName = CompanyName.Text;
                    save_changes.Robotodatel_PhoneNubmer = Telephone.Text;
                    save_changes.Robotodatel_Email = Email.Text;
                    save_changes.Robotodatel_YurAdress = UrAdress.Text;
                    save_changes.Robotodatel_Ogrn = Ogrn.Text;
                    save_changes.Robotodatel_VidDeatelnosti = Deatelnost.Text;
                    save_changes.Robotodatel_ChtoDelaet = HowDoYouDo.Text;
                    save_changes.Robotodatel_INN = INN.Text;
                    db.SaveChanges();
                    BtnSave.Visibility = Visibility.Hidden;
                    Email.IsReadOnly = true;
                    CompanyName.IsReadOnly = true;
                    Telephone.IsReadOnly = true;
                    UrAdress.IsReadOnly = true;
                    Ogrn.IsReadOnly = true;
                    Deatelnost.IsReadOnly = true;
                    HowDoYouDo.IsReadOnly = true;
                    INN.IsReadOnly = true;
                    int id = check[0].Robotodatel_Id;
                    List<Orders> test = (from us in db.Orders where us.Robotodatel_Id == id select us).ToList();
                    id = test[0].Orders_Id;
                    List<Order> chec = (from us in db.Order where us.Orders_Id == id  select us).ToList();
                    int i = 0;
                    while (true)
                    {
                        try
                        {
                            Order entity = db.Order.Find(chec[i].Order_Id);
                            entity.Order_Creator = CompanyName.Text;
                            entity.Order_Email = Email.Text;
                            entity.Order_Telephone = Telephone.Text;
                            db.SaveChanges(); 
                            i++;
                        }
                        catch 
                        {
                            break;
                        }

                    }
                    
                    MessageBox.Show("Изменения сохранены!");
                }
            }
        }
    }
}
