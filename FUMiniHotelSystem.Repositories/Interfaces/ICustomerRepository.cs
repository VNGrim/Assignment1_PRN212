using FUMiniHotelSystem.BusinessObjects.Models;

namespace FUMiniHotelSystem.Repositories.Interfaces;

public interface ICustomerRepository
{
    IEnumerable<Customer> GetAll();
    Customer? GetById(int id);
    Customer? GetByEmail(string email);
    IEnumerable<Customer> Search(string? keyword);
    Customer Add(Customer customer);
    void Update(Customer customer);
    void Delete(int id);
}
