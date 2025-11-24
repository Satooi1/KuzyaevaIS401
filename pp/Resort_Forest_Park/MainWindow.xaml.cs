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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Resort_Forest_Park
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Entities.Entities entities = new Entities.Entities();
        private string currentCaptcha;
        private DispatcherTimer timer;
        public MainWindow()
        {
            InitializeComponent();
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            var chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();
            currentCaptcha = new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            lblCaptcha.Text = currentCaptcha;
        }

        private void RefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
            txtCaptcha.Clear();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var login = txtLogin.Text.Trim();
            var password = txtPassword.Password;
            var captcha = txtCaptcha.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(captcha))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (captcha.ToUpper() != currentCaptcha.ToUpper())
            {
                MessageBox.Show("Неверная капча.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                GenerateCaptcha();
                txtCaptcha.Clear();
                return;
            }

            var employee = entities.Employees.FirstOrDefault(emp => emp.login == login);
            if (employee == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                GenerateCaptcha();
                txtCaptcha.Clear();
                return;
            }

            if (employee.password != password)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                GenerateCaptcha();
                txtCaptcha.Clear();
                return;
            }

            // Загружаем должность отдельно
            var position = entities.Positions.FirstOrDefault(p => p.id == employee.position_id);
            if (position == null)
            {
                MessageBox.Show("Должность сотрудника не найдена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string roleName = position.name;

            Window1 mainWin = new Window1(roleName, employee.id);

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMinutes(30);
            timer.Tick += (s, ev) =>
            {
                MessageBox.Show("Сессия завершена из-за неактивности.");
                mainWin.Close();
                this.Close();
            };
            timer.Start();

            mainWin.Show();
            this.Close();
        }
    }
}