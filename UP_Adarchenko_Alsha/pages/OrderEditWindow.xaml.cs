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

namespace UP_Adarchenko_Alsha.pages
{
    /// <summary>
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private Order _order;
        private User _currentUser;

        public OrderEditWindow(Order order, User user)
        {
            InitializeComponent();
            _currentUser = user;

            StatusCombo.ItemsSource = Core.db.Status.ToList();
            AddressCombo.ItemsSource = Core.db.PickupPoint.ToList();

            if (order != null)
            {
                _order = order;
                ArticleBox.Text = _order.Article;
                StatusCombo.SelectedValue = _order.StatusId;
                AddressCombo.SelectedValue = _order.PickUpPointId;
                OrderDatePicker.SelectedDate = _order.OrderDate;
                DeliveryDatePicker.SelectedDate = _order.ReceivingDate;
            }
            else
            {
                _order = new Order();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (StatusCombo.SelectedItem == null || AddressCombo.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _order.StatusId = (int)StatusCombo.SelectedValue;
            _order.PickUpPointId = (int)AddressCombo.SelectedValue;
            _order.OrderDate = OrderDatePicker.SelectedDate;
            _order.ReceivingDate = DeliveryDatePicker.SelectedDate;
            _order.Article = ArticleBox.Text;

            if (_order.Id == 0)
            {
                _order.Id = Core.db.Order.Any() ? Core.db.Order.Max(o => o.Id) + 1 : 1;
                _order.UserId = _currentUser.Id;
                _order.Code = new Random().Next(100, 999);
                _order.IsDeleted = false;
                Core.db.Order.Add(_order);
            }
            else
            {
                var existingOrder = Core.db.Order.Find(_order.Id);
                if (existingOrder != null)
                {
                    existingOrder.StatusId = _order.StatusId;
                    existingOrder.PickUpPointId = _order.PickUpPointId;
                    existingOrder.OrderDate = _order.OrderDate;
                    existingOrder.ReceivingDate = _order.ReceivingDate;
                }
            }

            Core.db.SaveChanges();
            Close();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_order.Id == 0) return;

            if (MessageBox.Show("Вы уверены, что хотите удалить заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var existingOrder = Core.db.Order.Find(_order.Id);
                if (existingOrder != null)
                {
                    existingOrder.IsDeleted = true;
                }
                Core.db.SaveChanges();
                Close();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}

