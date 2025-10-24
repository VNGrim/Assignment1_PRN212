using System.Windows;
using FUMiniHotelSystem.BusinessObjects.Models;
using DoDinhVanWPF.Infrastructure;

namespace DoDinhVanWPF.Views;

public partial class CustomerProfileWindow : Window
{
    private readonly Customer _model;
    public CustomerProfileWindow(Customer customer)
    {
        InitializeComponent();
        _model = customer;
        DataContext = _model;
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        _model.Password = Pwd.Password;
        if (string.IsNullOrWhiteSpace(_model.CustomerFullName) || string.IsNullOrWhiteSpace(_model.EmailAddress))
        {
            MessageBox.Show("Họ tên và Email là bắt buộc", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        AppServices.CustomerService.Update(_model);
        MessageBox.Show("Đã lưu hồ sơ", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void OnClose(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
