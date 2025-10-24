using FUMiniHotelSystem.BusinessObjects.Models;

namespace FUMiniHotelSystem.Repositories.Interfaces;

public interface IRoomTypeRepository
{
    IEnumerable<RoomType> GetAll();
    RoomType? GetById(int id);
}
