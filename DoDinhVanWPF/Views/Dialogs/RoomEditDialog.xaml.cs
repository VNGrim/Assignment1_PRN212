using System.Windows;
using FUMiniHotelSystem.BusinessObjects.Models;
using DoDinhVanWPF.Infrastructure;

namespace DoDinhVanWPF.Views.Dialogs;

public partial class RoomEditDialog : Window
{
    private readonly RoomInformation _model;
    public RoomEditDialog(RoomInformation model)
    {
        InitializeComponent();
        _model = model;
        DataContext = _model;
        CbbRoomType.ItemsSource = AppServices.RoomService.GetRoomTypes();
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
