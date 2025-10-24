using System.Windows;
using DoDinhVanWPF.ViewModels;
using DoDinhVanWPF.Views.Dialogs;
using FUMiniHotelSystem.BusinessObjects.Models;
using DoDinhVanWPF.Infrastructure;

namespace DoDinhVanWPF.Views;

public partial class CustomersWindow : Window
{
    private CustomersViewModel Vm => (CustomersViewModel)DataContext;

    public CustomersWindow()
    {
        InitializeComponent();
    }

    private void OnAdd(object sender, RoutedEventArgs e)
    {
        var newCustomer = Vm.AddNew()!;
        var dlg = new CustomerEditDialog(newCustomer);
        if (dlg.ShowDialog() == true)
        {
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerFullName) || string.IsNullOrWhiteSpace(newCustomer.EmailAddress))
            {
                MessageBox.Show("Họ tên và Email là bắt buộc", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            AppServices.CustomerService.Add(newCustomer);
            Vm.Reload();
        }
    }

    private void OnEdit(object sender, RoutedEventArgs e)
    {
        if (Vm.SelectedItem == null) return;
        var edit = new Customer
        {
            CustomerID = Vm.SelectedItem.CustomerID,
            CustomerFullName = Vm.SelectedItem.CustomerFullName,
            Telephone = Vm.SelectedItem.Telephone,
            EmailAddress = Vm.SelectedItem.EmailAddress,
            CustomerBirthday = Vm.SelectedItem.CustomerBirthday,
            CustomerStatus = Vm.SelectedItem.CustomerStatus,
            Password = Vm.SelectedItem.Password
        };
        var dlg = new CustomerEditDialog(edit);
        if (dlg.ShowDialog() == true)
        {
            if (string.IsNullOrWhiteSpace(edit.CustomerFullName) || string.IsNullOrWhiteSpace(edit.EmailAddress))
            {
                MessageBox.Show("Họ tên và Email là bắt buộc", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            AppServices.CustomerService.Update(edit);
            Vm.Reload();
        }
    }

    private void OnDelete(object sender, RoutedEventArgs e)
    {
        if (Vm.SelectedItem == null) return;
        if (MessageBox.Show($"Xóa khách hàng {Vm.SelectedItem.CustomerFullName}?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            AppServices.CustomerService.Delete(Vm.SelectedItem.CustomerID);
            Vm.Reload();
        }
    }
}
