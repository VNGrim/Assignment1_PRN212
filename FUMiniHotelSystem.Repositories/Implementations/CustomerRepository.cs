using FUMiniHotelSystem.BusinessObjects.Models;
using FUMiniHotelSystem.Repositories.Data;
using FUMiniHotelSystem.Repositories.Interfaces;

namespace FUMiniHotelSystem.Repositories.Implementations;

public class CustomerRepository : ICustomerRepository
{
    private readonly InMemoryDataContext _ctx = InMemoryDataContext.Instance;

    public Customer Add(Customer customer)
    {
        customer.CustomerID = _ctx.NextCustomerId();
        _ctx.Customers.Add(customer);
        return customer;
    }

    public void Delete(int id)
    {
        var c = _ctx.Customers.FirstOrDefault(x => x.CustomerID == id);
        if (c != null) _ctx.Customers.Remove(c);
    }

    public IEnumerable<Customer> GetAll() => _ctx.Customers.ToList();

    public Customer? GetByEmail(string email) => _ctx.Customers.FirstOrDefault(x => x.EmailAddress.Equals(email, StringComparison.OrdinalIgnoreCase));

    public Customer? GetById(int id) => _ctx.Customers.FirstOrDefault(x => x.CustomerID == id);

    public IEnumerable<Customer> Search(string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return GetAll();
        keyword = keyword.Trim().ToLowerInvariant();
        return _ctx.Customers.Where(x =>
            x.CustomerFullName.ToLowerInvariant().Contains(keyword) ||
            x.EmailAddress.ToLowerInvariant().Contains(keyword) ||
            x.Telephone.ToLowerInvariant().Contains(keyword));
    }

    public void Update(Customer customer)
    {
        var c = _ctx.Customers.FirstOrDefault(x => x.CustomerID == customer.CustomerID);
        if (c == null) return;
        c.CustomerFullName = customer.CustomerFullName;
        c.Telephone = customer.Telephone;
        c.EmailAddress = customer.EmailAddress;
        c.CustomerBirthday = customer.CustomerBirthday;
        c.CustomerStatus = customer.CustomerStatus;
        c.Password = customer.Password;
    }
}
