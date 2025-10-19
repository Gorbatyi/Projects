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
    /// Логика взаимодействия для Order_Redactor.xaml
    /// </summary>
    public partial class Order_Redactor : Window
    {
        public void refresh()
        {
            using (Entities db = new Entities())
            {
                List<Order> order = (from us in db.Order where us.Order_Id == Globals.ORDER_ID select us).ToList();
                Ustroistvo_Name.Text = order[0].Order_Name;
                Opisanie.Text = order[0].Order_Opisanie;
                Price.Text = order[0].Order_Value;
            }
        }
        public Order_Redactor()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Изменить
        {
            using (Entities db = new Entities()) 
            {
                if (string.IsNullOrEmpty(Ustroistvo_Name.Text) | string.IsNullOrEmpty(Opisanie.Text) )
                {
                    MessageBox.Show("Все поля должны быть заполнены!");
                }
                else 
                {
                    Order entity = db.Order.Find(Globals.ORDER_ID);
                    entity.Order_Name = Ustroistvo_Name.Text;
                    entity.Order_Opisanie = Opisanie.Text;
                    entity.Order_Value = Price.Text;
                    db.SaveChanges();
                    MessageBox.Show("Изменение успешно завершено!");
                    this.Close();
                }
            }
            
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
