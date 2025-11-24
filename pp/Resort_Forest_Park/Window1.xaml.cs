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

namespace Resort_Forest_Park
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        private string currentUserRole;
        private int currentEmployeeId;
        public Window1(string role, int employeeId)
        {
            InitializeComponent();
            currentUserRole = role;
            currentEmployeeId = employeeId;
            lblUser.Text = $"Добро пожаловать, {role}!";
            if (role == "Администратор")
            {
                MainFrame.Navigate(new Page1());
            }
            else if (role == "Продавец" || role == "Старший смены")
            {
                MainFrame.Navigate(new Page2());
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}