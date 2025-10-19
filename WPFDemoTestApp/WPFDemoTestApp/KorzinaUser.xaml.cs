using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Data.Linq;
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
using System.Data.Linq.Mapping;

namespace WPFDemoTestApp
{
    /// <summary>
    /// Логика взаимодействия для KorzinaUser.xaml
    /// </summary>
    public partial class KorzinaUser : Window
    {
        public KorzinaUser()
        {
            InitializeComponent();
            var currentTovar = DemoTestEntities1.GetContext().Korzina.ToList();//GetContext -> BDModel.Context.cs Не забыть
            Kor.ItemsSource = currentTovar;//Заполнение корзину
            using (DemoTestEntities1 db = new DemoTestEntities1())//
            {//Тут не доделано, но тут просто чуть-чуть мозга включить
                int fullPrice = 0;
                int SaleCost = 0;
                int FirstPrice = 0;
                foreach (Korzina item in db.Korzina)//Получаем айтемы из корзины
                {
                    FirstPrice += (int)item.Price;//разберете
                    SaleCost = FirstPrice / 100 * (int)item.Discount;
                    fullPrice = FirstPrice - SaleCost;

                }
                Obs_Summ.Content = fullPrice;
            }


        }

        private void Button_Click(object sender, RoutedEventArgs e)//Оформить
        {
            MessageBox.Show("Ваш заказ оформлен");//Вызываем всплывающе окно что товар оформлен
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Выход
        {
            MainWindow main = new MainWindow();//Создаем класс главного окна существующего
            main.Show();//Открываем окно авторизации
            this.Close();//Текущее закрываем
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)//Назад
        {
            Klient tov = new Klient();//Тоже что и Button_Click_1
            tov.Show();//Опять открываем список товаров
            this.Close();//Текущее закрываем
        }
        private void Button_Click_3(object sender, RoutedEventArgs e)//Удалить
        {
            var rowItem = (sender as Button).DataContext as Korzina;//Д.П.5
            //sender - то что послало нам сигнал, а Button это тип излучателя
            //DataContext as Tovar идет проверка что это из DataContext и из таблицы Tovar
            int id = rowItem.ID_Tovar;//Берется id товара излучателя
            using (DemoTestEntities1 db = new DemoTestEntities1())//Используется бд
            {
                var korz = db.Korzina.First(x => x.ID_Tovar == id);//Ищем и записываем товар благодаря id
                db.Korzina.Remove(korz);
                //Добавляем в корзину наш товар, нужно переносить все поля которые у нас будут в таблице Korzina
                db.SaveChanges();//Сохраняем изменения 

                MessageBox.Show($"{korz.Tovar_Name} Успешно удален");//Вызываем всплывающее окно с кнопкой - "ok" в котором сказано что такой-то товар добавлен в корзину

            }
            var currentTovar = DemoTestEntities1.GetContext().Korzina.ToList();//GetContext -> BDModel.Context.cs Не забыть
            Kor.ItemsSource = currentTovar;//Заполнение корзину
            //Тем самым обновляя её
        }
    }
}
