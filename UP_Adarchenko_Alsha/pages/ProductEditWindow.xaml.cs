using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private Product _product;
        private string _newImagePath;

        public ProductEditWindow(Product product, User user)
        {
            InitializeComponent();

            CategoryCombo.ItemsSource = App.db.Category.ToList();
            ManufacturerCombo.ItemsSource = App.db.Manufacturer.ToList();
            SupplierCombo.ItemsSource = App.db.Supplier.ToList();

            if (product != null)
            {
                _product = product;
                ArticleBox.Text = _product.Article;
                NameBox.Text = _product.Name;
                DescriptionBox.Text = _product.Description;
                CategoryCombo.SelectedValue = _product.CategoryId;
                ManufacturerCombo.SelectedValue = _product.ManufacturerId;
                SupplierCombo.SelectedValue = _product.SupplierId;
                PriceBox.Text = _product.Price.ToString();
                UnitBox.Text = _product.MeasurementUnit;
                StockBox.Text = _product.InStock.ToString();
                DiscountBox.Text = _product.Discount.ToString();

                ProductImage.Source = _product.ImagePath;
                _newImagePath = _product.Image;
            }
            else
            {
                _product = new Product();
                ProductImage.Source = _product.ImagePath;
            }
        }

        private void LoadImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg";

            if (dialog.ShowDialog() == true)
            {
                BitmapImage originalImg = new BitmapImage();
                originalImg.BeginInit();
                originalImg.UriSource = new Uri(dialog.FileName);
                originalImg.CacheOption = BitmapCacheOption.OnLoad;
                originalImg.EndInit();

                _newImagePath = Path.GetFileName(dialog.FileName);
                string destPath = Path.Combine(Environment.CurrentDirectory, "images", _newImagePath);

                string directoryPath = Path.GetDirectoryName(destPath);
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                if (originalImg.PixelWidth > 300 || originalImg.PixelHeight > 200)
                {
                    double ratio = Math.Min(300.0 / originalImg.PixelWidth, 200.0 / originalImg.PixelHeight);
                    TransformedBitmap tb = new TransformedBitmap(originalImg, new ScaleTransform(ratio, ratio));

                    using (FileStream stream = new FileStream(destPath, FileMode.Create))
                    {
                        BitmapEncoder encoder;
                        if (Path.GetExtension(destPath).ToLower() == ".png")
                        {
                            encoder = new PngBitmapEncoder();
                        }
                        else
                        {
                            encoder = new JpegBitmapEncoder();
                        }

                        encoder.Frames.Add(BitmapFrame.Create(tb));
                        encoder.Save(stream);
                    }
                }
                else
                {
                    if (Path.GetFullPath(dialog.FileName) != Path.GetFullPath(destPath))
                    {
                        File.Copy(dialog.FileName, destPath, true);
                    }
                }

                BitmapImage displayImg = new BitmapImage();
                displayImg.BeginInit();
                displayImg.UriSource = new Uri(destPath);
                displayImg.CacheOption = BitmapCacheOption.OnLoad;
                displayImg.EndInit();
                ProductImage.Source = displayImg;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(UnitBox.Text) ||
                CategoryCombo.SelectedItem == null ||
                ManufacturerCombo.SelectedItem == null ||
                SupplierCombo.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля (Наименование, Ед. изм., Категория, Производитель, Поставщик)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Некорректная цена. Значение должно быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(StockBox.Text, out int amount) || amount < 0)
            {
                MessageBox.Show("Некорректное количество. Значение должно быть неотрицательным целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(DiscountBox.Text, out int discount) || discount < 0)
            {
                MessageBox.Show("Некорректная скидка. Значение должно быть неотрицательным целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _product.Article = ArticleBox.Text;
            _product.Name = NameBox.Text;
            _product.Description = DescriptionBox.Text;
            _product.CategoryId = (int)CategoryCombo.SelectedValue;
            _product.ManufacturerId = (int)ManufacturerCombo.SelectedValue;
            _product.SupplierId = (int)SupplierCombo.SelectedValue;
            _product.Price = price;
            _product.MeasurementUnit = UnitBox.Text;
            _product.InStock = amount;
            _product.Discount = discount;

            if (_product.Id == 0)
            {
                _product.Id = App.db.Product.Any() ? App.db.Product.Max(p => p.Id) + 1 : 1;
                _product.IsDeleted = false;
                _product.Image = _newImagePath;
                _product.Article = ArticleBox.Text;

                App.db.Product.Add(_product);
            }
            else
            {
                if (_newImagePath != _product.Image && !string.IsNullOrWhiteSpace(_product.Image))
                {
                    string oldPath = Path.Combine(Environment.CurrentDirectory, "images", _product.Image);
                    if (File.Exists(oldPath))
                    {
                        try { File.Delete(oldPath); } catch { }
                    }
                }

                if (!string.IsNullOrWhiteSpace(_newImagePath) && _newImagePath != _product.Image)
                {
                    string ext = Path.GetExtension(_newImagePath);
                    string newFileName = _product.Id.ToString() + "_" + Guid.NewGuid().ToString().Substring(0, 4) + ext;
                    string tempPath = Path.Combine(Environment.CurrentDirectory, "images", _newImagePath);
                    string newPath = Path.Combine(Environment.CurrentDirectory, "images", newFileName);

                    if (File.Exists(tempPath))
                    {
                        if (File.Exists(newPath))
                            File.Delete(newPath);
                        File.Move(tempPath, newPath);
                    }
                    _product.Image = newFileName;
                }

                var existingProduct = App.db.Product.Find(_product.Id);
                if (existingProduct != null)
                {
                    existingProduct.Name = _product.Name;
                    existingProduct.Description = _product.Description;
                    existingProduct.CategoryId = _product.CategoryId;
                    existingProduct.ManufacturerId = _product.ManufacturerId;
                    existingProduct.SupplierId = _product.SupplierId;
                    existingProduct.Price = _product.Price;
                    existingProduct.MeasurementUnit = _product.MeasurementUnit;
                    existingProduct.InStock = _product.InStock;
                    existingProduct.Discount = _product.Discount;
                    existingProduct.Image = _product.Image;
                }
            }

            App.db.SaveChanges();
            Close();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_product.Id == 0) return;

            if (App.db.ProductOrder.Any(op => op.ProductId == _product.Id))
            {
                MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (!string.IsNullOrWhiteSpace(_product.Image))
                {
                    string path = Path.Combine(Environment.CurrentDirectory, "images", _product.Image);
                    if (File.Exists(path))
                    {
                        try { File.Delete(path); } catch { }
                    }
                }

                var existingProduct = App.db.Product.Find(_product.Id);
                if (existingProduct != null)
                {
                    existingProduct.IsDeleted = true;
                }
                App.db.SaveChanges();
                Close();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
