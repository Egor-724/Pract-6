using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Globalization;
using TriadaApp;

namespace Практическая_6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Triad t1;
        private Triad t2;
        private Random rnd = new Random(); //Две переменные для триад и генератор случ. чисел

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e) 
        {
            if (t1 == null && t2 == null)
            {
                t1 = new Triad(rnd.Next(1, 100), rnd.Next(1, 100), rnd.Next(1, 100));
                t2 = new Triad(rnd.Next(1, 100), rnd.Next(1, 100), rnd.Next(1, 100));

                tb_A1.Text = t1.First.ToString();
                tb_A2.Text = t1.Second.ToString();
                tb_A3.Text = t1.Third.ToString();

                tb_B1.Text = t2.First.ToString();
                tb_B2.Text = t2.Second.ToString();
                tb_B3.Text = t2.Third.ToString();

                lblResult.Text = "Случайные триады созданы!";
            }
            else
            {
                MessageBox.Show("Триады уже созданы! Используйте существующие.");
            }
        }

        private void btnCompare_Click(object sender, RoutedEventArgs e)
        {
            int a1, a2, a3, b1, b2, b3;

            if (int.TryParse(tb_A1.Text, out a1) &&
                int.TryParse(tb_A2.Text, out a2) &&
                int.TryParse(tb_A3.Text, out a3) &&
                int.TryParse(tb_B1.Text, out b1) &&
                int.TryParse(tb_B2.Text, out b2) &&
                int.TryParse(tb_B3.Text, out b3))
            {
                t1.SetParams(a1, a2, a3);
                t2.SetParams(b1, b2, b3);

                if (t1 > t2)
                    lblResult.Text = "Триада A > Триады B";
                else if (t1 < t2)
                    lblResult.Text = "Триада A < Триады B";
                else
                    lblResult.Text = "Триады равны";
            }
            else
            {
                MessageBox.Show("Введите корректные числа!", "Ошибка");
            }
        }

        private void btnIncreaseA_Click(object sender, RoutedEventArgs e)
        {
            if (t1 == null)
            {
                MessageBox.Show("Сначала создайте триаду A!", "Ошибка");
                return;
            }

            t1.SetParams();
            tb_A1.Text = t1.First.ToString();
            tb_A2.Text = t1.Second.ToString();
            tb_A3.Text = t1.Third.ToString();
        }

        private void btnIncreaseB_Click(object sender, RoutedEventArgs e)
        {
            if (t2 == null)
            {
                MessageBox.Show("Сначала создайте триаду B!", "Ошибка");
                return;
            }

            t2.SetParams();
            tb_B1.Text = t2.First.ToString();
            tb_B2.Text = t2.Second.ToString();
            tb_B3.Text = t2.Third.ToString();
        }

        private void btn_clear_Click(object sender, RoutedEventArgs e)
        {
            tb_B1.Clear();
            tb_B2.Clear();
            tb_B3.Clear();
            tb_A1.Clear();
            tb_A2.Clear();
            tb_A3.Clear();
            lblResult.Text = "Результат будет здесь";
            t1 = null;
            t2 = null;
        }

        private void btn_inf_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Создать класс Triad (тройка чисел).\nСоздать методы и свойства.\nОпределить метод сравнения триад:\nТриада p1 > p2, если (first.p1 > first.p2)\nили (first.p1 = first.p2) и (second.p1 > second.p2) и (third.p1 > third.p2).\nСоздать методы SetParams для установки параметров и увеличения всех чисел на 10.\nТакже создан наследник DateTriad для сравнения дат.");
        }

        private void btn_exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnCompareDates_Click(object sender, RoutedEventArgs e) 
        {
            int d1, m1, y1, d2, m2, y2;

            if (int.TryParse(tb_A1.Text, out d1) && // Считывает числа из полей 
                int.TryParse(tb_A2.Text, out m1) && 
                int.TryParse(tb_A3.Text, out y1) &&
                int.TryParse(tb_B1.Text, out d2) &&
                int.TryParse(tb_B2.Text, out m2) &&
                int.TryParse(tb_B3.Text, out y2))
            {
                var date1 = new DateTriad(d1, m1, y1); //Создает два объекта 
                var date2 = new DateTriad(d2, m2, y2);

                if (date1.ToDateTime() == DateTime.MinValue || date2.ToDateTime() == DateTime.MinValue) //Преобразует в DateTime
                {
                    MessageBox.Show("Некорректная дата! Убедитесь, что введены правильные числа.", "Ошибка");
                    return;
                }

                if (date1 > date2)
                    lblResult.Text = $"Дата A ({date1}) > Даты B ({date2})"; //Сравнение дат  
                else if (date1 < date2)
                    lblResult.Text = $"Дата A ({date1}) < Даты B ({date2})";
                else
                    lblResult.Text = $"Даты равны: {date1}";
            }
            else
            {
                MessageBox.Show("Введите корректные значения!", "Ошибка");
            }
        }
    }
}
