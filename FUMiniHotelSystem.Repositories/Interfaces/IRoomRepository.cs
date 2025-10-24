using FUMiniHotelSystem.BusinessObjects.Models;

namespace FUMiniHotelSystem.Repositories.Interfaces;

public interface IRoomRepository
{
    IEnumerable<RoomInformation> GetAll();
    RoomInformation? GetById(int id);
    IEnumerable<RoomInformation> Search(string? keyword, int? roomTypeId);
    RoomInformation Add(RoomInformation room);
    void Update(RoomInformation room);
    void Delete(int id);
}
