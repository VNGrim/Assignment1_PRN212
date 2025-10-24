using FUMiniHotelSystem.BusinessObjects.Models;
using FUMiniHotelSystem.Repositories.Data;
using FUMiniHotelSystem.Repositories.Interfaces;

namespace FUMiniHotelSystem.Repositories.Implementations;

public class BookingRepository : IBookingRepository
{
    private readonly InMemoryDataContext _ctx = InMemoryDataContext.Instance;

    public Booking Add(Booking booking)
    {
        booking.BookingID = _ctx.NextBookingId();
        _ctx.Bookings.Add(booking);
        return booking;
    }

    public void Delete(int id)
    {
        var b = _ctx.Bookings.FirstOrDefault(x => x.BookingID == id);
        if (b != null) _ctx.Bookings.Remove(b);
    }

    public IEnumerable<Booking> GetAll() => _ctx.Bookings.ToList();

    public IEnumerable<Booking> GetByCustomer(int customerId) => _ctx.Bookings.Where(x => x.CustomerID == customerId);

    public Booking? GetById(int id) => _ctx.Bookings.FirstOrDefault(x => x.BookingID == id);

    public void Update(Booking booking)
    {
        var b = _ctx.Bookings.FirstOrDefault(x => x.BookingID == booking.BookingID);
        if (b == null) return;
        b.CustomerID = booking.CustomerID;
        b.RoomID = booking.RoomID;
        b.CheckInDate = booking.CheckInDate;
        b.CheckOutDate = booking.CheckOutDate;
        b.TotalAmount = booking.TotalAmount;
        b.Status = booking.Status;
        b.IsOnline = booking.IsOnline;
    }
}
