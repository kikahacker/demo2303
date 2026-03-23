using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Demo2203.Context;
using Demo2203.Models;
using Demo2203.Windows.UserControls;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.Linq;

namespace Demo2203.Windows;

public partial class AdminWindow : Window
{
    public ObservableCollection<ProductUserControl> ProductsList { get; set; } = new ObservableCollection<ProductUserControl>();
    public ObservableCollection<Proizvoditel> ListProizvoditel { get; set; } = new ObservableCollection<Proizvoditel>();
    public AdminWindow()
    {
        InitializeComponent();
    }
    public AdminWindow(User user)
    {
        InitializeComponent();
        FIO.IsVisible = true;
        Role.IsVisible = true;
        DefaultList();
        var defaultProizvoditel = new Proizvoditel();
        defaultProizvoditel.Name = "Все производители";
        ListProizvoditel.Add(defaultProizvoditel);
        foreach (var proizvoditel in Helper.Database.Proizvoditels.ToList())
        {
            ListProizvoditel.Add(proizvoditel);
        }
        ProizvoditelSort.ItemsSource = ListProizvoditel;
        PriceSort.ItemsSource = new List<string>
        {
            "По умолчанию",
            "По возрастанию",
            "По убыванию",
        };
        PriceSort.SelectedIndex = 0;
        ProizvoditelSort.SelectedIndex = 0;
        FIO.Text = user.Fio;
        var role = Helper.Database.Roles.FirstOrDefault(r => r.RoleId.ToString() == user.RoleId.ToString());
        Role.Text = role.Name;
    }
    private void Exit(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var window = new MainWindow();
        window.Show();
        Close();
    }
    private void DefaultList()
    {

        foreach (var product in Helper.Database.Products.Include(p => p.Proizvoditel)
            .Include(p => p.Postavshik)
            .Include(p => p.Category)
            .Include(p => p.Unit)
            .ToList())
        {
            var productUC = new ProductUserControl();
            productUC.SetData(product);
            ProductsList.Add(productUC);
        }
        ProductsListBox.ItemsSource = ProductsList;
        UpdateCounter();
    }
    private void Search_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(Search.Text))
        {
            var SortedList = Helper.Database.Products.Include(p => p.Proizvoditel)
            .Include(p => p.Postavshik)
            .Include(p => p.Category)
            .Include(p => p.Unit)
            .Where(p => p.Name.ToLower().Contains(Search.Text.ToLower())
            || p.Description.ToLower().Contains(Search.Text.ToLower())
            || p.Article.ToLower().Contains(Search.Text.ToLower()))
            .ToList();
            if (SortedList.Count == 0)
            {
                ProductsList.Clear();
                return;
            }
            ProductsList.Clear();
            foreach (var product in SortedList)
            {

                var productUC = new ProductUserControl();
                productUC.SetData(product);
                ProductsList.Add(productUC);
            }
            ProductsListBox.ItemsSource = ProductsList;
            UpdateCounter();
        }
        else
        {
            DefaultList();
        }
    }

    private void PriceSort_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (PriceSort.SelectedIndex == 0)
        {
            DefaultList();
        }
        else if (PriceSort.SelectedIndex == 1)
        {
            ProductsList.Clear();
            foreach (var product in Helper.Database.Products.OrderBy(p => p.Price).ToList())
            {

                var productUC = new ProductUserControl();
                productUC.SetData(product);
                ProductsList.Add(productUC);
            }
            ProductsListBox.ItemsSource = ProductsList;
            UpdateCounter();
        }
        else if (PriceSort.SelectedIndex == 2)
        {
            ProductsList.Clear();
            foreach (var product in Helper.Database.Products.OrderByDescending(p => p.Price).ToList())
            {

                var productUC = new ProductUserControl();
                productUC.SetData(product);
                ProductsList.Add(productUC);
            }
            ProductsListBox.ItemsSource = ProductsList;
            UpdateCounter();
        }
    }

    private void ProizvoditelSort_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ProductsList.Clear();
        if (ProizvoditelSort.SelectedIndex == 0)
        {
            DefaultList();
        }
        else
        {
            foreach (var product in Helper.Database.Products.Where(p => p.Proizvoditel == ProizvoditelSort.SelectedItem).ToList())
            {
                var productUC = new ProductUserControl();
                productUC.SetData(product);
                ProductsList.Add(productUC);
            }
            ProductsListBox.ItemsSource = ProductsList;
            UpdateCounter();
        }
    }

    private void AddProduct(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var window = new AddProduct();
        window.ShowDialog(this);
    }
    private void UpdateCounter()
    {
        var sortedCount = ProductsList.Count();
        var allCount = Helper.Database.Products.ToList().Count;
        Counter.Text = $"{sortedCount} из {allCount}";
    }

    private void ProductsListBox_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        if(ProductsListBox.SelectedItem is ProductUserControl puc)
        {
            Product product = puc.ReturnProduct();
            var window = new AddProduct(product);
            window.ShowDialog(this);
        }
    }
}