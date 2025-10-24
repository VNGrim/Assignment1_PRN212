using FUMiniHotelSystem.BusinessObjects.Models;

namespace FUMiniHotelSystem.Repositories.Interfaces;

public interface IBookingRepository
{
    IEnumerable<Booking> GetAll();
    Booking? GetById(int id);
    IEnumerable<Booking> GetByCustomer(int customerId);
    Booking Add(Booking booking);
    void Update(Booking booking);
    void Delete(int id);
}
