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
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        private Entities.Entities entities = new Entities.Entities();
        public Page1()
        {
            InitializeComponent();
            LoadAllOrders();
        }

        private void LoadAllOrders(string clientEmailFilter = null)
        {
            var query = from order in entities.Orders
                        join client in entities.Clients on order.client_id equals client.id
                        join status in entities.OrderStatuses on order.status_id equals status.id
                        select new
                        {
                            order.id,
                            order.creation_date,
                            order.order_time,
                            client.full_name,
                            client.email,
                            status.name,
                            order.rental_time_minutes
                        };

            if (!string.IsNullOrEmpty(clientEmailFilter))
            {
                query = query.Where(x => x.email.Contains(clientEmailFilter));
            }

            dgOrders.ItemsSource = query.ToList();
        }

        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadAllOrders(txtFilterEmail.Text.Trim());
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtFilterEmail.Clear();
            LoadAllOrders();
        }
    }
}