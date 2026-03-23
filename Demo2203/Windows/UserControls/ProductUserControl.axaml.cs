using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Demo2203.Models;

namespace Demo2203.Windows.UserControls;

public partial class ProductUserControl : UserControl
{
    public Product _product {  get; set; } = new Product();
    public ProductUserControl()
    {
        InitializeComponent();
    }
    public void SetData(Product product)
    {
        _product = product;
        Article.Text = $"Артикль: {product.Article}";
        Name.Text = $"Наименование: {product.Name}";
        Description.Text = $"Описание: {product.Description}";
        Price.Text = $"Цена: {product.Price}";
        MaxDiscount.Text = $"Максимальная скидка: {product.MaxDiscount}";
        CurrentDiscount.Text = $"Текущая скидка: {product.CurrentDiscount}";
        Postavshik.Text = $"Поставщик: {product.Postavshik.Name}";
        Proizvoditel.Text = $"Производитель: {product.Proizvoditel.Name}";
        Category.Text = $"Категория: {product.Category.Name}";
        QuantityInStorage.Text = $"Остаток на складе: {product.QuantityInStorage} {product.Unit.Name}";
        var fallback = new Bitmap(AssetLoader.Open(new System.Uri("avares://Demo2203/Assets/picture.png")));
        if (string.IsNullOrWhiteSpace(product.Image))
        {
            Photo.Source = fallback;
        }
        else
        {
            try
            {
                Photo.Source = new Bitmap(AssetLoader.Open(new System.Uri($"avares://Demo2203/Assets/{product.Image}")));
            }
            catch
            {
                Photo.Source = fallback;
            }
        }
        if(product.QuantityInStorage == 0)
        {
            GridBack.Background = new SolidColorBrush(new Color(0, 200, 200, 200));
        }
    }
    public Product ReturnProduct()
    {
        return _product;
    }
}