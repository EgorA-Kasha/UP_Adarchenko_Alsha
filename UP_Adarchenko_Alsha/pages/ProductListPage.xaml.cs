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
    /// Логика взаимодействия для ProductListPage.xaml
    /// </summary>
    public partial class ProductListPage : Page
    {
        private User _currentUser;
        private List<Product> _allProducts;

        public ProductListPage(User user)
        {
            InitializeComponent();
            _currentUser = user;

            if (user != null)
            {
                UserNameText.Text = user.FullName;
                if (user.RoleId == 1 || user.RoleId == 2)
                {
                    FilterPanel.Visibility = Visibility.Visible;
                    OrdersButton.Visibility = Visibility.Visible;

                    var suppliers = Core.db.Supplier.ToList();
                    suppliers.Insert(0, new Supplier { Id = -1, Name = "Все поставщики" });
                    FilterCombo.ItemsSource = suppliers;
                    FilterCombo.DisplayMemberPath = "Name";
                    FilterCombo.SelectedIndex = 0;
                }
                if (user.RoleId == 1)
                {
                    AddButton.Visibility = Visibility.Visible;
                }
            }
            else
            {
                UserNameText.Text = "Гость";
            }

            Loaded += (s, e) => LoadData();
        }

        private void LoadData()
        {
            _allProducts = Core.db.Product.Where(p => p.IsDeleted == false || p.IsDeleted == null).ToList();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (FilterCombo == null || SearchBox == null || SortCombo == null || _allProducts == null)
                return;

            var query = _allProducts.AsEnumerable();

            if (FilterCombo.SelectedItem is Supplier selectedSupplier && selectedSupplier.Id != -1)
            {
                query = query.Where(p => p.SupplierId == selectedSupplier.Id);
            }

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string search = SearchBox.Text.ToLower();
                query = query.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(search)) ||
                    (p.Description != null && p.Description.ToLower().Contains(search)) ||
                    (p.Category != null && p.Category.Name.ToLower().Contains(search)) ||
                    (p.Manufacturer != null && p.Manufacturer.Name.ToLower().Contains(search)) ||
                    (p.Supplier != null && p.Supplier.Name.ToLower().Contains(search))
                );
            }

            switch (SortCombo.SelectedIndex)
            {
                case 1: query = query.OrderBy(p => p.InStock); break;
                case 2: query = query.OrderByDescending(p => p.InStock); break;
            }

            ProductsList.ItemsSource = query.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void BackButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new LoginPage());
        private void OrdersButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OrderListPage(_currentUser));

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.Windows.OfType<ProductEditWindow>().Any() || Application.Current.Windows.OfType<OrderEditWindow>().Any())
            {
                MessageBox.Show("Окно редактирования уже открыто", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var window = new ProductEditWindow(null, _currentUser);
            window.Closed += (s, args) => LoadData();
            window.Show();
        }

        private void ProductsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_currentUser == null || _currentUser.RoleId != 1) return;

            if (Application.Current.Windows.OfType<ProductEditWindow>().Any() || Application.Current.Windows.OfType<OrderEditWindow>().Any())
            {
                MessageBox.Show("Окно редактирования уже открыто", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedProduct = ProductsList.SelectedItem as Product;
            if (selectedProduct != null)
            {
                var window = new ProductEditWindow(selectedProduct, _currentUser);
                window.Closed += (s, args) => LoadData();
                window.Show();
            }
        }
    }
}
