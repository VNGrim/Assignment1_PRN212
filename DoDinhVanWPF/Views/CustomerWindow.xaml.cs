using System.Windows;
using FUMiniHotelSystem.BusinessObjects.Models;

namespace DoDinhVanWPF.Views;

public partial class CustomerWindow : Window
{
    public CustomerWindow(Customer customer)
    {
        InitializeComponent();
        DataContext = customer;
    }

    private Customer Model => (Customer)DataContext;

    private void OnOpenProfile(object sender, RoutedEventArgs e)
    {
        var current = Model;
        new CustomerProfileWindow(current).ShowDialog();
        // ép UI refresh vì Customer không INotifyPropertyChanged
        var refreshed = new Customer
        {
            CustomerID = current.CustomerID,
            CustomerFullName = current.CustomerFullName,
            Telephone = current.Telephone,
            EmailAddress = current.EmailAddress,
            CustomerBirthday = current.CustomerBirthday,
            CustomerStatus = current.CustomerStatus,
            Password = current.Password
        };
        DataContext = refreshed;
    }

    private void OnOpenHistory(object sender, RoutedEventArgs e)
    {
        new BookingHistoryWindow(Model).ShowDialog();
    }
}
