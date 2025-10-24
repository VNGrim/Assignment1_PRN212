using System.Windows;
using DoDinhVanWPF.ViewModels;
using DoDinhVanWPF.Views.Dialogs;
using FUMiniHotelSystem.BusinessObjects.Models;
using DoDinhVanWPF.Infrastructure;

namespace DoDinhVanWPF.Views;

public partial class RoomsWindow : Window
{
    private RoomsViewModel Vm => (RoomsViewModel)DataContext;

    public RoomsWindow()
    {
        InitializeComponent();
    }

    private void OnAdd(object sender, RoutedEventArgs e)
    {
        var model = new RoomInformation { RoomStatus = 1 };
        var dlg = new RoomEditDialog(model);
        if (dlg.ShowDialog() == true)
        {
            if (string.IsNullOrWhiteSpace(model.RoomNumber) || model.RoomPricePerDate <= 0 || model.RoomMaxCapacity <= 0)
            {
                MessageBox.Show("Số phòng, Giá/ngày (>0), và Sức chứa (>0) là bắt buộc.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            AppServices.RoomService.Add(model);
            Vm.Reload();
        }
    }

    private void OnEdit(object sender, RoutedEventArgs e)
    {
        if (Vm.SelectedItem == null) return;
        var edit = new RoomInformation
        {
            RoomID = Vm.SelectedItem.RoomID,
            RoomNumber = Vm.SelectedItem.RoomNumber,
            RoomDescription = Vm.SelectedItem.RoomDescription,
            RoomMaxCapacity = Vm.SelectedItem.RoomMaxCapacity,
            RoomStatus = Vm.SelectedItem.RoomStatus,
            RoomPricePerDate = Vm.SelectedItem.RoomPricePerDate,
            RoomTypeID = Vm.SelectedItem.RoomTypeID
        };
        var dlg = new RoomEditDialog(edit);
        if (dlg.ShowDialog() == true)
        {
            if (string.IsNullOrWhiteSpace(edit.RoomNumber) || edit.RoomPricePerDate <= 0 || edit.RoomMaxCapacity <= 0)
            {
                MessageBox.Show("Số phòng, Giá/ngày (>0), và Sức chứa (>0) là bắt buộc.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            AppServices.RoomService.Update(edit);
            Vm.Reload();
        }
    }

    private void OnDelete(object sender, RoutedEventArgs e)
    {
        if (Vm.SelectedItem == null) return;
        if (MessageBox.Show($"Xóa phòng {Vm.SelectedItem.RoomNumber}?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            AppServices.RoomService.Delete(Vm.SelectedItem.RoomID);
            Vm.Reload();
        }
    }
}
