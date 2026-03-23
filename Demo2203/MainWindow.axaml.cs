using Avalonia.Controls;
using Demo2203.Context;
using Demo2203.Models;
using Demo2203.Windows;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Linq;
namespace Demo2203
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void Auth(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Login.Text) || string.IsNullOrWhiteSpace(Password.Text))
            {
                var message = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Все поля должны быть заполнены", ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                message.ShowWindowDialogAsync(this);
            }
            else
            {
                User? user = Helper.Database.Users.FirstOrDefault(u => u.Login == Login.Text && u.Password == Password.Text);
                if (user != null)
                {
                    if (user.RoleId == 3 || user.RoleId == 2)
                    {
                        var window = new UserAndManagerWindow(user);
                        window.Show();
                        Close();
                    }
                    if(user.RoleId == 1)
                    {
                        var window = new AdminWindow(user);
                        window.Show();
                        Close();
                    }
                }
                else
                {
                    var message = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Логин или пароль введены неверно", ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                    message.ShowWindowDialogAsync(this);
                }
            }
        }

        private void Guest_Mode(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var window = new UserAndManagerWindow();
            window.Show();
            Close();
        }
    }
}