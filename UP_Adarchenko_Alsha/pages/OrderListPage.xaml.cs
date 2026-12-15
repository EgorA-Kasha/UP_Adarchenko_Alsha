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

namespace UP_Adarchenko_Alsha.pages
{
    /// <summary>
    /// Логика взаимодействия для OrderListPage.xaml
    /// </summary>
    public partial class OrderListPage : Page
    {
        private User _currentUser;
        public OrderListPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            UserNameText.Text = user.FullName;

            if (user.RoleId == 1)
            {
                AddButton.Visibility = Visibility.Visible;
            }

            Loaded += (s, e) => LoadData();
        }

        private void LoadData()
        {
            OrdersList.ItemsSource = Core.db.Order.Where(o => o.IsDeleted ==  false).ToList();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.Windows.OfType<ProductEditWindow>().Any() || Application.Current.Windows.OfType<OrderEditWindow>().Any())
            {
                MessageBox.Show("Окно редактирования уже открыто", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var window = new OrderEditWindow(null, _currentUser);
            window.Closed += (s, args) => LoadData();
            window.Show();
        }

        private void OrdersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_currentUser.RoleId != 1) return;

            if (Application.Current.Windows.OfType<ProductEditWindow>().Any() || Application.Current.Windows.OfType<OrderEditWindow>().Any())
            {
                MessageBox.Show("Окно редактирования уже открыто", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedOrder = OrdersList.SelectedItem as Order;
            if (selectedOrder != null)
            {
                var window = new OrderEditWindow(selectedOrder, _currentUser);
                window.Closed += (s, args) => LoadData();
                window.Show();
            }
        }
    }
}
