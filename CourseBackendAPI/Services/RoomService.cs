using AutoMapper;
using CourseBackendAPI.Data;
using CourseBackendAPI.DTOs.RoomDTOs;
using CourseBackendAPI.Exceptions;
using CourseBackendAPI.Models;
using CourseBackendAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseBackendAPI.Services
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public RoomService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task CreateAsync(RoomCreateDTO room)
        {
            await _context.Rooms.AddAsync(_mapper.Map<Room>(room));
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == id);
            if (room is null) throw new NotFoundException("Not found");
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<RoomUIDTO>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<RoomUIDTO>>(await _context.Rooms.Include(r => r.Groups).ToListAsync());
        }

        public async Task<RoomUIDTO> GetByIdAsync(int id)
        {
            var room = await _context.Rooms.Include(r => r.Groups).FirstOrDefaultAsync(r => r.Id == id);
            if (room is null) throw new NotFoundException("Not found");
            return _mapper.Map<RoomUIDTO>(room);
        }

        public async Task<IEnumerable<RoomUIDTO>> SearchAsync(string name)
        {
            var rooms = await _context.Rooms
                .Include(r => r.Groups)
                .Where(r => r.Name.Contains(name))
                .ToListAsync();

            return _mapper.Map<IEnumerable<RoomUIDTO>>(rooms);
        }


        public async Task<IEnumerable<RoomUIDTO>> SortByCapacityAsync(string key)
        {
            var rooms = _context.Rooms.Include(r => r.Groups).AsQueryable();

            switch (key.ToLower())
            {
                case "asc":
                    rooms = rooms.OrderBy(r => r.Capacity);
                    break;

                case "desc":
                    rooms = rooms.OrderByDescending(r => r.Capacity);
                    break;

                default:
                    throw new ArgumentException("Invalid sort key. Use asc or desc.");
            }

            return _mapper.Map<IEnumerable<RoomUIDTO>>(
                await rooms.ToListAsync()
            );
        }

        public async Task UpdateAsync(int id, RoomUpdateDTO room)
        {
            var previousRoom = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == id);
            if (previousRoom is null) throw new NotFoundException("Not found");
            _mapper.Map(room, previousRoom);
            await _context.SaveChangesAsync();

        }
    }
}
