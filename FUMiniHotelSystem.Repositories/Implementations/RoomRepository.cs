using FUMiniHotelSystem.BusinessObjects.Models;
using FUMiniHotelSystem.Repositories.Data;
using FUMiniHotelSystem.Repositories.Interfaces;

namespace FUMiniHotelSystem.Repositories.Implementations;

public class RoomRepository : IRoomRepository
{
    private readonly InMemoryDataContext _ctx = InMemoryDataContext.Instance;

    public RoomInformation Add(RoomInformation room)
    {
        room.RoomID = _ctx.NextRoomId();
        _ctx.Rooms.Add(room);
        return room;
    }

    public void Delete(int id)
    {
        var r = _ctx.Rooms.FirstOrDefault(x => x.RoomID == id);
        if (r != null) _ctx.Rooms.Remove(r);
    }

    public IEnumerable<RoomInformation> GetAll() => _ctx.Rooms.ToList();

    public RoomInformation? GetById(int id) => _ctx.Rooms.FirstOrDefault(x => x.RoomID == id);

    public IEnumerable<RoomInformation> Search(string? keyword, int? roomTypeId)
    {
        IEnumerable<RoomInformation> q = _ctx.Rooms;
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim().ToLowerInvariant();
            q = q.Where(x => x.RoomNumber.ToLowerInvariant().Contains(k) || x.RoomDescription.ToLowerInvariant().Contains(k));
        }
        if (roomTypeId.HasValue)
        {
            q = q.Where(x => x.RoomTypeID == roomTypeId.Value);
        }
        return q;
    }

    public void Update(RoomInformation room)
    {
        var r = _ctx.Rooms.FirstOrDefault(x => x.RoomID == room.RoomID);
        if (r == null) return;
        r.RoomNumber = room.RoomNumber;
        r.RoomDescription = room.RoomDescription;
        r.RoomMaxCapacity = room.RoomMaxCapacity;
        r.RoomStatus = room.RoomStatus;
        r.RoomPricePerDate = room.RoomPricePerDate;
        r.RoomTypeID = room.RoomTypeID;
    }
}
