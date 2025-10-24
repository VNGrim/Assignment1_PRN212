using FUMiniHotelSystem.BusinessObjects.Models;
using FUMiniHotelSystem.Repositories.Interfaces;

namespace FUMiniHotelSystem.Services;

public class CustomerService
{
    private readonly ICustomerRepository _repo;
    public CustomerService(ICustomerRepository repo) => _repo = repo;

    public IEnumerable<Customer> GetAll() => _repo.GetAll();
    public IEnumerable<Customer> Search(string? keyword) => _repo.Search(keyword);
    public Customer? GetById(int id) => _repo.GetById(id);
    public Customer Add(Customer c) => _repo.Add(c);
    public void Update(Customer c) => _repo.Update(c);
    public void Delete(int id) => _repo.Delete(id);
}
