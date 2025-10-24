using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DoDinhVanWPF.Infrastructure;
using FUMiniHotelSystem.BusinessObjects.Models;

namespace DoDinhVanWPF.ViewModels;

public partial class RoomsViewModel : ObservableObject
{
    public ObservableCollection<RoomInformation> Items { get; } = new();

    [ObservableProperty]
    private string keyword = string.Empty;

    [ObservableProperty]
    private int? roomTypeId = null;

    [ObservableProperty]
    private RoomInformation? selectedItem;

    public IEnumerable<RoomType> RoomTypes => AppServices.RoomService.GetRoomTypes();

    public RoomsViewModel()
    {
        Reload();
    }

    [RelayCommand]
    public void Reload()
    {
        Items.Clear();
        foreach (var r in AppServices.RoomService.Search(Keyword, RoomTypeId))
            Items.Add(r);
    }
}
