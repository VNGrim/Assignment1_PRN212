using FUMiniHotelSystem.BusinessObjects.Models;
using FUMiniHotelSystem.Repositories.Interfaces;

namespace FUMiniHotelSystem.Services;

public class BookingService
{
    private readonly IBookingRepository _repo;
    public BookingService(IBookingRepository repo) => _repo = repo;

    public IEnumerable<Booking> GetAll() => _repo.GetAll();
    public IEnumerable<Booking> GetByCustomer(int customerId) => _repo.GetByCustomer(customerId);
    public Booking? GetById(int id) => _repo.GetById(id);
    public Booking Add(Booking b) => _repo.Add(b);
    public void Update(Booking b) => _repo.Update(b);
    public void Delete(int id) => _repo.Delete(id);

    public IEnumerable<Booking> Report(DateTime start, DateTime end)
        => _repo.GetAll().Where(x => x.CheckInDate >= start && x.CheckOutDate <= end)
                         .OrderByDescending(x => x.TotalAmount);
}
