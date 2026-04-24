using neneticket_backend.Data;
using neneticket_backend.DTO.Rooms;
using neneticket_backend.Models;
using neneticket_backend.Repositories.Interfaces;
using neneticket_backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace neneticket_backend.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepo;
        private readonly ApplicationDbContext _context;

        public RoomService(IRoomRepository roomRepo, ApplicationDbContext context)
        {
            _roomRepo = roomRepo;
            _context = context;
        }

        private RoomDto MapToDto(Room r) => new RoomDto
        {
            Id = r.Id,
            Name = r.Name,
            CinemaBranchId = r.CinemaBranchId,
            CinemaName = r.CinemaBranch?.Cinema?.Name ?? "N/A",
            BranchName = r.CinemaBranch?.Name ?? "N/A",
            IsActive = r.IsActive,
            TotalSeats = r.Seats?.Count ?? 0
        };

        public async Task<IEnumerable<RoomDto>> GetAllRoomsAsync()
        {
            var rooms = await _roomRepo.GetAllAsync();
            return rooms.Select(MapToDto);
        }

        public async Task<RoomDto?> GetRoomDetailAsync(int id)
        {
            var room = await _roomRepo.GetByIdAsync(id);
            return room != null ? MapToDto(room) : null;
        }

        public async Task<RoomDto> CreateRoomWithSeatsAsync(CreateRoomDto dto)
        {
            var room = new Room
            {
                Name = dto.Name,
                CinemaBranchId = dto.CinemaBranchId,
                IsActive = true
            };

            await _roomRepo.AddAsync(room);
            await _roomRepo.SaveChangesAsync();

            var seats = new List<Seat>();

            for (int r = 0; r < dto.Rows; r++)
            {
                string rowName = ((char)('A' + r)).ToString();

                for (int c = 1; c <= dto.Cols; c++)
                {
                    seats.Add(new Seat
                    {
                        RoomId = room.Id,
                        Row = rowName,
                        Number = c,
                        SeatType = "Normal"
                    });
                }
            }

            _context.Seats.AddRange(seats);
            await _context.SaveChangesAsync();

            var createdRoom = await _roomRepo.GetByIdAsync(room.Id);
            return MapToDto(createdRoom!);
        }

        public async Task<bool> UpdateRoomAsync(int id, UpdateRoomDto dto)
        {
            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return false;

            room.Name = dto.Name;
            room.CinemaBranchId = dto.CinemaBranchId;
            room.UpdatedAt = DateTime.Now;

            _roomRepo.Update(room);
            return await _roomRepo.SaveChangesAsync();
        }

        public async Task<bool> ActivateRoomAsync(int id)
        {
            var room = await _context.Rooms.IgnoreQueryFilters().FirstOrDefaultAsync(r => r.Id == id);
            if (room == null) return false;

            room.IsActive = true;
            room.UpdatedAt = DateTime.Now;

            _roomRepo.Update(room);
            return await _roomRepo.SaveChangesAsync();
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return false;

            room.IsActive = false;
            room.UpdatedAt = DateTime.Now;

            _roomRepo.Update(room);
            return await _roomRepo.SaveChangesAsync();
        }
    }
}