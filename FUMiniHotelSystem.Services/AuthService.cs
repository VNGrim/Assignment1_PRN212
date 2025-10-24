using FUMiniHotelSystem.BusinessObjects.Models;
using FUMiniHotelSystem.Repositories.Interfaces;

namespace FUMiniHotelSystem.Services;

public class AuthResult
{
    public bool Success { get; set; }
    public string Role { get; set; } = string.Empty; // Admin or Customer
    public Customer? Customer { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class AuthService
{
    private readonly ICustomerRepository _customers;
    private readonly string _adminEmail;
    private readonly string _adminPassword;

    public AuthService(ICustomerRepository customers, string adminEmail, string adminPassword)
    {
        _customers = customers;
        _adminEmail = adminEmail;
        _adminPassword = adminPassword;
    }

    public AuthResult Authenticate(string email, string password)
    {
        if (email.Equals(_adminEmail, StringComparison.OrdinalIgnoreCase) && password == _adminPassword)
        {
            return new AuthResult { Success = true, Role = "Admin" };
        }
        var c = _customers.GetByEmail(email);
        if (c != null && c.Password == password && c.CustomerStatus == 1)
        {
            return new AuthResult { Success = true, Role = "Customer", Customer = c };
        }
        return new AuthResult { Success = false, Message = "Email hoặc mật khẩu không đúng" };
    }
}
