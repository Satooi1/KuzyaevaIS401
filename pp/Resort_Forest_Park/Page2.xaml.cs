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

namespace Resort_Forest_Park
{
    /// <summary>
    /// Логика взаимодействия для Page2.xaml
    /// </summary>
    public partial class Page2 : Page
    {
        private Entities.Entities entities = new Entities.Entities();
        private Entities.Clients selectedClient;
        private List<Entities.Services> selectedServices = new List<Entities.Services>();

        public Page2()
        {
            InitializeComponent();
            LoadServices();
            LoadAllClients();
        }

        private void LoadServices()
        {
            cmbServices.ItemsSource = entities.Services.ToList();
            cmbServices.SelectedIndex = -1;
        }

        private void LoadAllClients()
        {
            // Таблица "Все клиенты" НЕ очищается после оформления заказа
            dgAllClients.ItemsSource = entities.Clients.ToList();
        }

        private void btnFindClient_Click(object sender, RoutedEventArgs e)
        {
            var window = new ClientSearchWindow();
            if (window.ShowDialog() == true)
            {
                selectedClient = window.SelectedClient;
                lblClientInfo.Text = selectedClient.full_name;
            }
        }

        private void btnNewClient_Click(object sender, RoutedEventArgs e)
        {
            var window = new ClientEditWindow();
            if (window.ShowDialog() == true)
            {
                selectedClient = window.Client;
                lblClientInfo.Text = selectedClient.full_name;
                LoadAllClients(); // обновить список всех клиентов
            }
        }

        private void btnAddService_Click(object sender, RoutedEventArgs e)
        {
            var service = cmbServices.SelectedItem as Entities.Services;
            if (service == null)
            {
                MessageBox.Show("Выберите услугу из списка.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedServices.Any(s => s.id == service.id))
            {
                MessageBox.Show("Эта услуга уже добавлена в заказ.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            selectedServices.Add(service);
            lstSelectedServices.Items.Add(service.name);
        }

        private void btnRemoveService_Click(object sender, RoutedEventArgs e)
        {
            if (lstSelectedServices.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedServiceName = lstSelectedServices.SelectedItem.ToString();
            var serviceToRemove = selectedServices.FirstOrDefault(s => s.name == selectedServiceName);
            if (serviceToRemove != null)
            {
                selectedServices.Remove(serviceToRemove);
                lstSelectedServices.Items.Remove(selectedServiceName);
            }
        }

        private void ClearForm()
        {
            // Очищаем ВСЁ, кроме таблицы "Все клиенты"
            selectedClient = null;
            lblClientInfo.Text = "Клиент не выбран";

            selectedServices.Clear();
            lstSelectedServices.Items.Clear();

            cmbServices.SelectedIndex = -1;
            txtRentalTime.Text = "60";
        }

        private void btnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента.");
                return;
            }
            if (selectedServices.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну услугу.");
                return;
            }
            if (!int.TryParse(txtRentalTime.Text, out int minutes) || minutes <= 0)
            {
                MessageBox.Show("Укажите корректное время аренды (положительное число).");
                return;
            }

            try
            {
                // Создаём заказ
                var order = new Entities.Orders
                {
                    creation_date = DateTime.Today,
                    order_time = DateTime.Now.TimeOfDay,
                    client_id = selectedClient.id,
                    status_id = 1, // "Новый"
                    rental_time_minutes = minutes
                };

                entities.Orders.Add(order);
                entities.SaveChanges();

                // === РЕШЕНИЕ ОШИБКИ: генерация уникальных ID для OrderServices ===
                int nextServiceId = entities.OrderServices.Any()
                    ? entities.OrderServices.Max(os => os.id) + 1
                    : 1;

                foreach (var svc in selectedServices)
                {
                    entities.OrderServices.Add(new Entities.OrderServices
                    {
                        id = nextServiceId++, // ← гарантируем уникальность
                        order_id = order.id,
                        service_id = svc.id
                    });
                }

                entities.SaveChanges();

                MessageBox.Show("Заказ оформлен успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Очищаем форму, но НЕ трогаем dgAllClients
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}