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

namespace WpfApp11
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Массив на 7 сотрудников
        Employee[] employees = new Employee[7];
        int count = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            //В случае переполненного массива
            if (count >= 7)
            {
                MessageBox.Show("Таблица заполнена! Введено максимум 7 сотрудников.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            //Проверка ФИО
            if (string.IsNullOrWhiteSpace(TbFullName.Text)) { MessageBox.Show("Введите ФИО!"); return; }
            foreach (char c in TbFullName.Text)
            {
                if (!((c >= 'А' && c <= 'я') || c == ' ' || c == '-'))
                {
                    MessageBox.Show("ФИО должно содержать только русские буквы, пробелы и дефисы!");
                    return;
                }
            }

            //Проверка Должности
            if (string.IsNullOrWhiteSpace(TbPosition.Text)) { MessageBox.Show("Введите должность!"); return; }
            foreach (char c in TbPosition.Text)
            {
                if (!((c >= 'А' && c <= 'я') || c == ' '))
                {
                    MessageBox.Show("Должность должна содержать только буквы и пробелы!");
                    return;
                }
            }

            //Проверка стажа
            if (!int.TryParse(TbExperience.Text, out int exp) || exp < 0)
            {
                MessageBox.Show("Стаж должен быть положительным целым числом!");
                return;
            }

            //Проверка оклада
            if (!decimal.TryParse(TbSalary.Text, out decimal sal) || sal < 0)
            {
                MessageBox.Show("Оклад должен быть положительным числом!");
                return;
            }

            //Проверка пола
            string gender = RbMale.IsChecked == true ? "М" : (RbFemale.IsChecked == true ? "Ж" : "");
            if (gender == "")
            {
                MessageBox.Show("Выберите пол сотрудника!");
                return;
            }

            //Записываем данные в массиВ
            employees[count].FullName = TbFullName.Text;
            employees[count].Gender = gender;
            employees[count].Position = TbPosition.Text;
            employees[count].Experience = exp;
            employees[count].Salary = sal;

            count++;

            //Очщаем поля
            TbFullName.Clear();
            TbPosition.Clear();
            TbExperience.Clear();
            TbSalary.Clear();
            RbMale.IsChecked = false;
            RbFemale.IsChecked = false;
        }

        //Кнопка позакат
        private void BtnShow_Click(object sender, RoutedEventArgs e)
        {
            if (count == 0)
            {
                MessageBox.Show("Список пуст. Сначала добавьте сотрудников.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string report = "";
            decimal totalSalary = 0;

            for (int i = 0; i < count; i++)
            {
                report += $"{i + 1}) {employees[i].ToString()}\n";
                totalSalary += employees[i].Salary;
            }

            //Средний оклад
            decimal averageSalary = totalSalary / count;

           
            LbOutput.ItemsSource = null; 
            LbOutput.Items.Clear();

            string[] lines = report.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                LbOutput.Items.Add(line);
            }

  
            LbOutput.Items.Add("--------------------------------------------------");
            LbOutput.Items.Add($"СРЕДНИЙ ОКЛАД ПО КОМПАНИИ: {averageSalary:F2} руб.");
        }


        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Практическая работа №8\n" +
                "Вариант 5\n" +
                "Заполнить таблицу со списком сотрудников на 7 человек\n\n" +
                "Выполнила Оганян эээ\n",
                "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}