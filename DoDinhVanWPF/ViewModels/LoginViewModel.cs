using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DoDinhVanWPF.Infrastructure;
using FUMiniHotelSystem.Services;

namespace DoDinhVanWPF.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string message = string.Empty;

    public event Action<string, FUMiniHotelSystem.BusinessObjects.Models.Customer?>? LoginSucceeded; // role, customer

    [RelayCommand]
    private void Login()
    {
        var result = AppServices.AuthService.Authenticate(Email, Password);
        if (result.Success)
        {
            LoginSucceeded?.Invoke(result.Role, result.Customer);
            Message = string.Empty;
        }
        else
        {
            Message = result.Message;
        }
    }
}
