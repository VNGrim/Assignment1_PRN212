using FUMiniHotelSystem.BusinessObjects.Models;
using FUMiniHotelSystem.Repositories.Data;
using FUMiniHotelSystem.Repositories.Interfaces;

namespace FUMiniHotelSystem.Repositories.Implementations;

public class RoomTypeRepository : IRoomTypeRepository
{
    private readonly InMemoryDataContext _ctx = InMemoryDataContext.Instance;

    public IEnumerable<RoomType> GetAll() => _ctx.RoomTypes.ToList();

    public RoomType? GetById(int id) => _ctx.RoomTypes.FirstOrDefault(x => x.RoomTypeID == id);
}
