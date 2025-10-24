using System.Windows;
using DoDinhVanWPF.Infrastructure;
using FUMiniHotelSystem.BusinessObjects.Models;

namespace DoDinhVanWPF.Views;

public partial class BookingHistoryWindow : Window
{
    private readonly Customer _customer;
    public BookingHistoryWindow(Customer customer)
    {
        InitializeComponent();
        _customer = customer;
        Title = $"Lịch sử đặt phòng - {_customer.CustomerFullName}";
        var data = AppServices.BookingService.GetByCustomer(_customer.CustomerID);
        grid.ItemsSource = data;
    }
}
