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
    /// Логика взаимодействия для Administrator.xaml
    /// </summary>
    public partial class Administrator : Window
    {
        public void refresh()
        {
            using (Entities db = new Entities())
            {
                
                List<Order> order = (from us in db.Order select us).ToList();
                Res.ItemsSource = order;
            }
        }
        public void refresh2()
        {
            using (Entities db = new Entities())
            {

                List<Order> order = (from us in db.Order where us.Order_Status == "В обработке" select us).ToList();
                Res.ItemsSource = order;
            }
        }
        public void refres3()
        {
            using (Entities db = new Entities())
            {

                List<Order> order = (from us in db.Order where us.Order_Status == "В процессе" select us).ToList();
                Res.ItemsSource = order;
            }
        }
        public void refres4()
        {
            using (Entities db = new Entities())
            {

                List<Order> order = (from us in db.Order where us.Order_Status == "Завершен" select us).ToList();
                Res.ItemsSource = order;
            }
        }
        public Administrator()
        {
            InitializeComponent();
            refreshComboBox.Items.Add(new ComboBoxItem() { Content = "Показать все" });
            refreshComboBox.Items.Add(new ComboBoxItem() { Content = "Показать в обработке" });
            refreshComboBox.Items.Add(new ComboBoxItem() { Content = "Показать в процессе" });
            refreshComboBox.Items.Add(new ComboBoxItem() { Content = "Показать завершенные" });
            refreshComboBox.SelectedItem = refreshComboBox.Items[0];
            refresh();
        }

        private void Button_Prosmotr(object sender, RoutedEventArgs e)//Просмотреть
        {
            var rowItem = (sender as Button).DataContext as Order;
            Globals.ORDER_ID = rowItem.Order_Id;
            Order_Redactor order_Redactor = new Order_Redactor();
            order_Redactor.ShowDialog();
            refresh();
        }
        private void Button_Chat(object sender, RoutedEventArgs e)//Открыть чат
        {
            var rowItem = (sender as Button).DataContext as Order;
            Globals.ORDER_ID = rowItem.Order_Id;
            Chatt chat = new Chatt();
            chat.ShowDialog();
        }
        private void Button_Del(object sender, RoutedEventArgs e)//Удалить
        {
            var rowItem = (sender as Button).DataContext as Order;
            int id = rowItem.Order_Id;
            using (Entities db = new Entities())
            {
                var del = db.Order.First(x => x.Order_Id == id);
                db.Order.Remove(del);
                db.SaveChanges();
                refresh();
            }

        }
        private void Button_ChangeStatus(object sender, RoutedEventArgs e)//Изменить статус
        {
            using (Entities db = new Entities())
            {
                var rowItem = (sender as Button).DataContext as Order;
                int id = rowItem.Order_Id;
                Order entity = db.Order.Find(id);
                if(entity.Order_Status == "В обработке")
                {
                    entity.Order_Status = "В процессе";
                    db.SaveChanges();
                }
                else if(entity.Order_Status == "В процессе")
                {
                    entity.Order_Status = "Завершен";
                    db.SaveChanges();
                }
                else if (entity.Order_Status == "Завершен")
                {
                    entity.Order_Status = "В процессе";
                    db.SaveChanges();
                }
                refresh();
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)//Назад
        {
            MainWindow back = new MainWindow();
            back.Show();
            this.Close();
        }

        private void refresh_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (((ComboBoxItem)(((ComboBox)sender).SelectedItem)).Content.ToString() == "Показать все")
            {
                refresh();
            }
            else if (((ComboBoxItem)(((ComboBox)sender).SelectedItem)).Content.ToString() == "Показать в обработке")
            {
                refresh2();
            }
            else if (((ComboBoxItem)(((ComboBox)sender).SelectedItem)).Content.ToString() == "Показать в процессе")
            {
                refres3();
            }
            else if (((ComboBoxItem)(((ComboBox)sender).SelectedItem)).Content.ToString() == "Показать завершенные")
            {
                refres4();
            }
        }
    }
}
