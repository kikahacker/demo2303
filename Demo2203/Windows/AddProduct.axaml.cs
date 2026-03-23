using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Demo2203.Context;
using Demo2203.Models;
using MsBox.Avalonia;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Demo2203.Windows;

public partial class AddProduct : Window
{
    public ObservableCollection<Unit> UnitList { get; set; } = new ObservableCollection<Unit>();
    public ObservableCollection<Postavshik> PostavshikiList { get; set; } = new ObservableCollection<Postavshik>();
    public ObservableCollection<Proizvoditel> ProizvoditeliList { get; set; } = new ObservableCollection<Proizvoditel>();
    public ObservableCollection<Category> CategoryList { get; set; } = new ObservableCollection<Category>();

    public bool WhatIsThis = false;
    public AddProduct()
    {
        InitializeComponent();
        foreach (var unit in Helper.Database.Units.ToList())
        {
            UnitList.Add(unit);
        }
        UnitCB.ItemsSource = UnitList;
        foreach (var postavshik in Helper.Database.Postavshiks.ToList())
        {
            PostavshikiList.Add(postavshik);
        }
        PostavshikiCB.ItemsSource = PostavshikiList;
        foreach (var proizvoditel in Helper.Database.Proizvoditels.ToList())
        {
            ProizvoditeliList.Add(proizvoditel);
        }
        ProizvoditeliCB.ItemsSource = ProizvoditeliList;
        foreach (var category in Helper.Database.Categories.ToList())
        {
            CategoryList.Add(category);
        }
        CategoryCB.ItemsSource = CategoryList;
        WhatIsThis = true;
    }
    public AddProduct(Product product)
    {
        InitializeComponent();
        foreach (var unit in Helper.Database.Units.ToList())
        {
            UnitList.Add(unit);
        }
        UnitCB.ItemsSource = UnitList;
        foreach (var postavshik in Helper.Database.Postavshiks.ToList())
        {
            PostavshikiList.Add(postavshik);
        }
        PostavshikiCB.ItemsSource = PostavshikiList;
        foreach (var proizvoditel in Helper.Database.Proizvoditels.ToList())
        {
            ProizvoditeliList.Add(proizvoditel);
        }
        ProizvoditeliCB.ItemsSource = ProizvoditeliList;
        foreach (var category in Helper.Database.Categories.ToList())
        {
            CategoryList.Add(category);
        }
        CategoryCB.ItemsSource = CategoryList;
        Article.Text = product.Article;
        Name.Text = product.Name;
        Description.Text = product.Description;
        Price.Text = product.Price.ToString();
        MaxDiscount.Text = product.MaxDiscount.ToString();
        ActualDiscount.Text = product.CurrentDiscount.ToString();
        Quantity.Text = product.QuantityInStorage.ToString();
        CategoryCB.SelectedItem = product.Category;
        ProizvoditeliCB.SelectedItem = product.Proizvoditel;
        PostavshikiCB.SelectedItem = product.Postavshik;
        UnitCB.SelectedItem = product.Unit;
        WhatIsThis = false;
        addButton.Text = "Обновить";
        Title.Text = $"Изменение товара {product.Article}";
        DeleteButton.IsVisible = true;
    }

    private void Cancel(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private async void Add(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Product productAdd = new Product();
        if (Check(Article.Text)
            || Check(Name.Text)
            || Check(Description.Text)
            || Check(Price.Text)
            || Check(MaxDiscount.Text)
            || Check(ActualDiscount.Text)
            || Check(Quantity.Text)
            || CategoryCB.SelectedItem == null
            || UnitCB.SelectedItem == null
            || ProizvoditeliCB.SelectedItem == null
            || PostavshikiCB.SelectedItem == null
            )
        {
            var message = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Все поля должны быть заполнены/выбраны", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await message.ShowWindowDialogAsync(this);
        }
        else
        {
            productAdd.Article = Article.Text;
            productAdd.Name = Name.Text;
            productAdd.Description = Description.Text;
            productAdd.Price = Convert.ToDouble(Price.Text);
            productAdd.Unit = (Unit?)UnitCB.SelectedItem;
            productAdd.Proizvoditel = (Proizvoditel?)ProizvoditeliCB.SelectedItem;
            productAdd.Postavshik = (Postavshik?)PostavshikiCB.SelectedItem;
            productAdd.Category = (Category?)CategoryCB.SelectedItem;
            productAdd.MaxDiscount = Convert.ToInt32(MaxDiscount.Text);
            productAdd.CurrentDiscount = Convert.ToInt32(ActualDiscount.Text);
            productAdd.QuantityInStorage = Convert.ToInt32(Quantity.Text);
            if (WhatIsThis)
            {
                var messageComplete = MessageBoxManager.GetMessageBoxStandard("Подтверждение", "Вы точно хотите добавить товар", MsBox.Avalonia.Enums.ButtonEnum.YesNo, MsBox.Avalonia.Enums.Icon.Warning);
                var result = await messageComplete.ShowAsync();
                if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
                {
                    Helper.Database.Products.Add(productAdd);
                    var message = MessageBoxManager.GetMessageBoxStandard("Успех", "Товар успешно добавлен", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
                    var result1 = await message.ShowAsync();
                    if (result1 == MsBox.Avalonia.Enums.ButtonResult.Ok || result1 == MsBox.Avalonia.Enums.ButtonResult.Abort)
                    {
                        Close();
                    }
                }
            }
            else
            {
                var messageComplete = MessageBoxManager.GetMessageBoxStandard("Подтверждение", "Вы точно хотите обновить товар", MsBox.Avalonia.Enums.ButtonEnum.YesNo, MsBox.Avalonia.Enums.Icon.Warning);
                var result = await messageComplete.ShowAsync();
                if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
                {
                    Helper.Database.Products.Update(productAdd);
                    var message = MessageBoxManager.GetMessageBoxStandard("Успех", "Товар успешно обновлен", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
                    var result1 = await message.ShowAsync();
                    if (result1 == MsBox.Avalonia.Enums.ButtonResult.Ok || result1 == MsBox.Avalonia.Enums.ButtonResult.Abort)
                    {
                        Close();
                    }
                }
            }

        }
    }
    private bool Check(string str)
    {
        if (string.IsNullOrWhiteSpace(str))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private async void  Delete(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Product productAdd = new Product();
        productAdd.Article = Article.Text;
        productAdd.Name = Name.Text;
        productAdd.Description = Description.Text;
        productAdd.Price = Convert.ToDouble(Price.Text);
        productAdd.Unit = (Unit?)UnitCB.SelectedItem;
        productAdd.Proizvoditel = (Proizvoditel?)ProizvoditeliCB.SelectedItem;
        productAdd.Postavshik = (Postavshik?)PostavshikiCB.SelectedItem;
        productAdd.Category = (Category?)CategoryCB.SelectedItem;
        productAdd.MaxDiscount = Convert.ToInt32(MaxDiscount.Text);
        productAdd.CurrentDiscount = Convert.ToInt32(ActualDiscount.Text);
        productAdd.QuantityInStorage = Convert.ToInt32(Quantity.Text);
        if (!WhatIsThis)
        {
            var messageComplete = MessageBoxManager.GetMessageBoxStandard("Подтверждение", "Вы точно хотите удалить товар", MsBox.Avalonia.Enums.ButtonEnum.YesNo, MsBox.Avalonia.Enums.Icon.Warning);
            var result = await messageComplete.ShowAsync();
            if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
            {
                Helper.Database.Products.Remove(productAdd);
                var message = MessageBoxManager.GetMessageBoxStandard("Успех", "Товар успешно удален", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
                var result1 = await message.ShowAsync();
                if (result1 == MsBox.Avalonia.Enums.ButtonResult.Ok || result1 == MsBox.Avalonia.Enums.ButtonResult.Abort)
                {
                    Close();
                }
            }
        }
    }
}