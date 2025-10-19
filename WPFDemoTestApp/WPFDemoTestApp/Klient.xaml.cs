using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

namespace WPFDemoTestApp
{
    /// <summary>
    /// Логика взаимодействия для Klient.xaml
    /// </summary>
    public partial class Klient : Window
    {
        
        public Klient()
        {
            InitializeComponent();
            var currentTovar = DemoTestEntities1.GetContext().Tovar.ToList();//GetContext -> BDModel.Context.cs Не забыть
            Res.ItemsSource = currentTovar;//Заполнение списка товаров товарами
        }

        private void Button_Click(object sender, RoutedEventArgs e)//Корзина
        {
            KorzinaUser korzina = new KorzinaUser();//Аналогично как и в MainWindow 
            korzina.Show();//Показать корзину
            this.Close();//Текущее окно закрыть
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)//Выход
        {
            MainWindow ma = new MainWindow();//Аналогично как и в MainWindow
            ma.Show();//Открыть окно авторизации
            this.Close();//Текущее окно закрыть
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)//Добавить
        {
            var rowItem = (sender as Button).DataContext as Tovar;//Д.П.5
            //sender - то что послало нам сигнал, а Button это тип излучателя
            //DataContext as Tovar идет проверка что это из DataContext и из таблицы Tovar
            int id = rowItem.ID_Tovar;//Берется id товара излучателя
            using (DemoTestEntities1 db = new DemoTestEntities1())//Используется бд
            {
                var tovar = db.Tovar.First(x => x.ID_Tovar == id);//Ищем и записываем товар благодаря id
                                    
                    db.Korzina.Add(new Korzina() { ID_Tovar = tovar.ID_Tovar, Tovar_Name = tovar.Tovar_Name, Opisanie = tovar.Opisanie, Price = tovar.Price, Image = tovar.Image, Discount = tovar.Discount, Manufacturer = tovar.Manufacturer, Count = 1});
                    //Добавляем в корзину наш товар, нужно переносить все поля которые у нас будут в таблице Korzina
                    db.SaveChanges();//Сохраняем изменения 

                    MessageBox.Show($"{tovar.Tovar_Name} Добавлено в корзину");//Вызываем всплывающее окно с кнопкой - "ok" в котором сказано что такой-то товар добавлен в корзину
                
            }
        }

        private void Poisc_TextChanged(object sender, TextChangedEventArgs e)//TextBox метод реализации поиска
        {
            if (Poisc.Text != "")//Если поле TextBox не пустое
            {
                using (DemoTestEntities1 db = new DemoTestEntities1())//Объявляем db
                {   
                    List<Tovar> users = (from us in db.Tovar where us.Tovar_Name.ToString().Substring(0, Poisc.Text.Length) == Poisc.Text select us).ToList();//Д.М.2
                    //Д.М.2
                    //Таже конструкция что и в авторизации за малым исключением мы сравниваем наше поле TextBox со всеми строками из таблицы
                    //Конкретно про us.Tovar_Name.ToString().Substring(0, Poisc.Text.Length)
                    //us.Tovar_Name - us переменная к которой привязана таблица из db Tovar_Name это конкретная колонка, в нашем случае в ней записанны все названия товаров
                    //.ToString() - конвертируем данные в тип String
                    //Метод .Substring(0, Poisc.Text.Length) - сохраняет из стринговой переменной символы с (n по x), в нашем случае с 0 - начальное значение, по Poisc.Text.Length - текст введенный
                    //в TextBox, а именно его длинна Length. Poisc.Text - метод Text обязателен в нашем случае
                    Res.ItemsSource = users;//Добавляем полученный результат в Res

                }
            }
            else//Если пустое
            {
                var currentTovar = DemoTestEntities1.GetContext().Tovar.ToList();//GetContext -> BDModel.Context.cs Не забыть
                //В переменную записывается таблица Tovar
                Res.ItemsSource = currentTovar;//Заполнение списка товаров товарами
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)//Сортировка
        {
            if (btn_sort.Content.ToString() == "~")//Если текст на кнопке ~
            {
                btn_sort.Content = "<";//Меняется текст кнопки на <
                using (DemoTestEntities1 db = new DemoTestEntities1())//Объявляем db
                {
                    List<Tovar> users = (from i in db.Tovar orderby i.Price select i).ToList();//Д.М.3
                    //from как мы обращаемся к бд
                    //in из db из какой таблицы
                    //orderby сортировка по i.Price - просто будет по возрастанию
                    //select выбрать из i - как from
                    Res.ItemsSource = users;//Добавляем полученный результат в Res
                }
            }
            else if (btn_sort.Content.ToString() == "<")//Если текст на кнопке <
                //Сортировка с большего к меньшему
            {
                btn_sort.Content = ">";//Меняется текст на кнопке >
                using (DemoTestEntities1 db = new DemoTestEntities1())//Объявляем db
                {
                    List<Tovar> users = (from i in db.Tovar.OrderByDescending(i => i.Price) select i).ToList();//Д.М.4
                    //from так-жже как и сверхху и in
                    //db.Tovar.OrderByDescending() - сортировка с условием, в нашем случае с самого большого к малому в (условие i - ячейка которую он проверяет i.Price все ячейки из столбца)
                    Res.ItemsSource = users;//Добавляем полученный результат в Res
                }
            }
            else//Иначе
            {
                btn_sort.Content = "~";//Меняется текст на кнопке на ~
                //Остальное как и везде
                var currentTovar = DemoTestEntities1.GetContext().Tovar.ToList();//GetContext -> BDModel.Context.cs Не забыть
                Res.ItemsSource = currentTovar;//Заполнение списка товаров товарами
            }
        }

    }
}