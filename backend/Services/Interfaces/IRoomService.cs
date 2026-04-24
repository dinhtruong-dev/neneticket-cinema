using neneticket_backend.DTO.Rooms;
using neneticket_backend.Models;

namespace neneticket_backend.Services.Interfaces
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomDto>> GetAllRoomsAsync();
        Task<RoomDto?> GetRoomDetailAsync(int id);
        Task<RoomDto> CreateRoomWithSeatsAsync(CreateRoomDto dto);

        Task<bool> UpdateRoomAsync(int id, UpdateRoomDto dto);

        Task<bool> ActivateRoomAsync(int id);
        Task<bool> DeleteRoomAsync(int id);
    }
}