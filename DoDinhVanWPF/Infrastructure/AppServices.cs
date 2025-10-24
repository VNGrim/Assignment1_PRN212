using Microsoft.Extensions.Configuration;
using FUMiniHotelSystem.Repositories.Interfaces;
using FUMiniHotelSystem.Repositories.Implementations;
using FUMiniHotelSystem.Services;

namespace DoDinhVanWPF.Infrastructure;

public static class AppServices
{
    public static IConfiguration Configuration { get; private set; } = default!;

    public static ICustomerRepository CustomerRepository { get; private set; } = default!;
    public static IRoomRepository RoomRepository { get; private set; } = default!;
    public static IRoomTypeRepository RoomTypeRepository { get; private set; } = default!;
    public static IBookingRepository BookingRepository { get; private set; } = default!;

    public static AuthService AuthService { get; private set; } = default!;
    public static CustomerService CustomerService { get; private set; } = default!;
    public static RoomService RoomService { get; private set; } = default!;
    public static BookingService BookingService { get; private set; } = default!;

    public static void Initialize()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        Configuration = builder.Build();

        // repositories
        CustomerRepository = new CustomerRepository();
        RoomRepository = new RoomRepository();
        RoomTypeRepository = new RoomTypeRepository();
        BookingRepository = new BookingRepository();

        // services
        var adminEmail = Configuration["AdminAccount:Email"] ?? string.Empty;
        var adminPassword = Configuration["AdminAccount:Password"] ?? string.Empty;
        AuthService = new AuthService(CustomerRepository, adminEmail, adminPassword);
        CustomerService = new CustomerService(CustomerRepository);
        RoomService = new RoomService(RoomRepository, RoomTypeRepository);
        BookingService = new BookingService(BookingRepository);
    }
}
