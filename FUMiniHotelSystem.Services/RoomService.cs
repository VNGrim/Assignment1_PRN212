using FUMiniHotelSystem.BusinessObjects.Models;
using FUMiniHotelSystem.Repositories.Interfaces;

namespace FUMiniHotelSystem.Services;

public class RoomService
{
    private readonly IRoomRepository _rooms;
    private readonly IRoomTypeRepository _roomTypes;
    public RoomService(IRoomRepository rooms, IRoomTypeRepository roomTypes)
    {
        _rooms = rooms;
        _roomTypes = roomTypes;
    }

    public IEnumerable<RoomInformation> GetAll() => _rooms.GetAll();
    public RoomInformation? GetById(int id) => _rooms.GetById(id);
    public IEnumerable<RoomInformation> Search(string? keyword, int? roomTypeId) => _rooms.Search(keyword, roomTypeId);
    public RoomInformation Add(RoomInformation r) => _rooms.Add(r);
    public void Update(RoomInformation r) => _rooms.Update(r);
    public void Delete(int id) => _rooms.Delete(id);

    public IEnumerable<RoomType> GetRoomTypes() => _roomTypes.GetAll();
}
