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
    /// Логика взаимодействия для ClientSearchWindow.xaml
    /// </summary>
    public partial class ClientSearchWindow : Window
    {
        private Entities.Entities entities = new Entities.Entities();
        public Entities.Clients SelectedClient { get; private set; }

        public ClientSearchWindow()
        {
            InitializeComponent();
            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "Введите email, паспорт или ФИО...")
                    txtSearch.Text = "";
            };
            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                    txtSearch.Text = "Введите email, паспорт или ФИО...";
            };
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = txtSearch.Text.Trim();
            if (query == "Введите email, паспорт или ФИО...") query = "";

            var clients = entities.Clients.AsQueryable();

            if (!string.IsNullOrEmpty(query))
            {
                clients = clients.Where(c =>
                    c.full_name.Contains(query) ||
                    c.email.Contains(query) ||
                    c.passport_data.Contains(query)
                );
            }

            dgClients.ItemsSource = clients.ToList();
        }

        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            var client = dgClients.SelectedItem as Entities.Clients;
            if (client == null)
            {
                MessageBox.Show("Выберите клиента из списка.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedClient = client;
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}