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
            }
            else
            {
                UserNameText.Text = "Гость";
            }

            Loaded += (s, e) => LoadData();
        }

        private void LoadData()
        {
            _allProducts = App.db.Product.Where(p => p.IsDeleted == false || p.IsDeleted == null).ToList();
            var query = _allProducts.AsEnumerable();
            ProductsList.ItemsSource = query.ToList();
        }
        private void BackButton_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new LoginPage());
    }
}
