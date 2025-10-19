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
    /// Логика взаимодействия для Order_Smotr.xaml
    /// </summary>
    public partial class Order_Smotr : Window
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
        public Order_Smotr()
        {
            InitializeComponent();
            refresh();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
