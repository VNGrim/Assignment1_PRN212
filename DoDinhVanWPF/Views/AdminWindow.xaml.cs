using System.Windows;

namespace DoDinhVanWPF.Views;

public partial class AdminWindow : Window
{
    public AdminWindow()
    {
        InitializeComponent();
    }

    private void OnOpenCustomers(object sender, RoutedEventArgs e)
    {
        new CustomersWindow().ShowDialog();
    }

    private void OnOpenRooms(object sender, RoutedEventArgs e)
    {
        new RoomsWindow().ShowDialog();
    }

    private void OnOpenReport(object sender, RoutedEventArgs e)
    {
        new ReportWindow().ShowDialog();
    }
}
