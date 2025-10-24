using System.Windows;
using FUMiniHotelSystem.BusinessObjects.Models;

namespace DoDinhVanWPF.Views.Dialogs;

public partial class CustomerEditDialog : Window
{
    private readonly Customer _model;
    public CustomerEditDialog(Customer model)
    {
        InitializeComponent();
        _model = model;
        DataContext = _model;
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        _model.Password = Pwd.Password;
        DialogResult = true;
        Close();
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
