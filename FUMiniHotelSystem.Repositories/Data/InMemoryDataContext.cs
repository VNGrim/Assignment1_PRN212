using FUMiniHotelSystem.BusinessObjects.Models;

namespace FUMiniHotelSystem.Repositories.Data;

public sealed class InMemoryDataContext
{
    private static readonly Lazy<InMemoryDataContext> _instance = new(() => new InMemoryDataContext());
    public static InMemoryDataContext Instance => _instance.Value;

    public List<Customer> Customers { get; } = new();
    public List<RoomType> RoomTypes { get; } = new();
    public List<RoomInformation> Rooms { get; } = new();
    public List<Booking> Bookings { get; } = new();

    private int _customerSeq = 1;
    private int _roomTypeSeq = 1;
    private int _roomSeq = 1;
    private int _bookingSeq = 1;

    private InMemoryDataContext()
    {
        Seed();
    }

    private void Seed()
    {
        var rt1 = new RoomType { RoomTypeID = _roomTypeSeq++, RoomTypeName = "Standard", TypeDescription = "Standard room", TypenNote = "" };
        var rt2 = new RoomType { RoomTypeID = _roomTypeSeq++, RoomTypeName = "Deluxe", TypeDescription = "Deluxe room", TypenNote = "" };
        RoomTypes.AddRange(new[] { rt1, rt2 });

        Rooms.Add(new RoomInformation { RoomID = _roomSeq++, RoomNumber = "101", RoomDescription = "Standard single", RoomMaxCapacity = 2, RoomStatus = 1, RoomPricePerDate = 50, RoomTypeID = rt1.RoomTypeID });
        Rooms.Add(new RoomInformation { RoomID = _roomSeq++, RoomNumber = "201", RoomDescription = "Deluxe double", RoomMaxCapacity = 4, RoomStatus = 1, RoomPricePerDate = 120, RoomTypeID = rt2.RoomTypeID });

        Customers.Add(new Customer
        {
            CustomerID = _customerSeq++,
            CustomerFullName = "Nguyen Van A",
            Telephone = "0900000001",
            EmailAddress = "a@example.com",
            CustomerBirthday = new DateTime(1995, 1, 1),
            CustomerStatus = 1,
            Password = "123456"
        });
    }

    public int NextCustomerId() => _customerSeq++;
    public int NextRoomTypeId() => _roomTypeSeq++;
    public int NextRoomId() => _roomSeq++;
    public int NextBookingId() => _bookingSeq++;
}
