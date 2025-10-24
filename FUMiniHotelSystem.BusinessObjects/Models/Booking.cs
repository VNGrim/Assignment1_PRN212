namespace FUMiniHotelSystem.BusinessObjects.Models;

public class Booking
{
    public int BookingID { get; set; }
    public int CustomerID { get; set; }
    public int RoomID { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled
    public bool IsOnline { get; set; } // true: online, false: offline
}
