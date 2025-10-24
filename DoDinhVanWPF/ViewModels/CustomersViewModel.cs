using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DoDinhVanWPF.Infrastructure;
using FUMiniHotelSystem.BusinessObjects.Models;

namespace DoDinhVanWPF.ViewModels;

public partial class CustomersViewModel : ObservableObject
{
    public ObservableCollection<Customer> Items { get; } = new();

    [ObservableProperty]
    private string keyword = string.Empty;

    [ObservableProperty]
    private Customer? selectedItem;

    public CustomersViewModel()
    {
        Reload();
    }

    [RelayCommand]
    public void Reload()
    {
        Items.Clear();
        foreach (var c in AppServices.CustomerService.Search(Keyword))
            Items.Add(c);
    }

    public Customer? AddNew()
    {
        var c = new Customer { CustomerStatus = 1 };
        return c;
    }
}
