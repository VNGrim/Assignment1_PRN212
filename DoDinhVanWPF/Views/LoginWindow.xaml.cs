using System.Windows;
using DoDinhVanWPF.ViewModels;
using FUMiniHotelSystem.BusinessObjects.Models;

namespace DoDinhVanWPF.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm = new();
    public LoginWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        _vm.LoginSucceeded += OnLoginSucceeded;
    }

    private void OnLoginClick(object sender, RoutedEventArgs e)
    {
        // Sync password from PasswordBox to ViewModel
        _vm.Password = Pwd.Password;
        _vm.LoginCommand.Execute(null);
    }

    private void OnExitClick(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void OnLoginSucceeded(string role, Customer? customer)
    {
        Window next;
        if (role == "Admin") next = new AdminWindow();
        else next = new CustomerWindow(customer!);
        next.Show();
        this.Close();
    }
}
