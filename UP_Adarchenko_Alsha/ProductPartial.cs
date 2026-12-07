using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP_Adarchenko_Alsha
{
    public partial class Product
    {
        public bool IsHighDiscount => Discount > 15;

        public ImageSource ImagePath
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Image))
                {
                    string localPath = Path.Combine(Environment.CurrentDirectory, "images", Image);
                    if (File.Exists(localPath))
                    {
                        try
                        {
                            BitmapImage bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = new Uri(localPath, UriKind.Absolute);
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.EndInit();
                            return bitmap;
                        }
                        catch { }
                    }

                    string resourcePath = $"pack://application:,,,/images/{Image}";
                    try
                    {
                        return new BitmapImage(new Uri(resourcePath, UriKind.Absolute));
                    }
                    catch { }
                }
                return new BitmapImage(new Uri("pack://application:,,,/images/picture.png", UriKind.Absolute));
            }
        }

        public decimal FinalPrice
        {
            get
            {
                return Price - (Price * Discount / 100m);
            }
        }
    }
}