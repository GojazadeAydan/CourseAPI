using AutoMapper;
using CourseBackendAPI.Data;
using CourseBackendAPI.DTOs.GroupDTOs;
using CourseBackendAPI.Exceptions;
using CourseBackendAPI.Models;
using CourseBackendAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseBackendAPI.Services
{
    public class GroupService : IGroupService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GroupService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task CreateAsync(GroupCreateDTO group)
        {
            bool roomExists = await _context.Rooms.AnyAsync(r => r.Id == group.RoomId);
            if (!roomExists) throw new NotFoundException("Room not found");

            await _context.Groups.AddAsync(_mapper.Map<Group>(group));
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var group = await _context.Groups.FirstOrDefaultAsync(g => g.Id == id);
            if (group is null) throw new NotFoundException("Not found");
            _context.Groups.Remove(group);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<GroupUIDTO>> GetAllAsync()
        {
            var groups = await _context.Groups
                .Include(g => g.Room)
                .ToListAsync();

            return _mapper.Map<IEnumerable<GroupUIDTO>>(groups);
        }

        public async Task<GroupUIDTO> GetByIdAsync(int id)
        {
            var group = await _context.Groups
                .Include(g => g.Room)
                .FirstOrDefaultAsync(g => g.Id == id);
            if (group is null) throw new NotFoundException("Not found");
            return _mapper.Map<GroupUIDTO>(group);
        }

        public async Task<IEnumerable<GroupUIDTO>> SearchAsync(string name)
        {
            var groups = await _context.Groups
                .Include(g => g.Room)
                .Where(g => g.Name.Contains(name))
                .ToListAsync();

            return _mapper.Map<IEnumerable<GroupUIDTO>>(groups);
        }

        public async Task UpdateAsync(int id, GroupUpdateDTO group)
        {
            var previousGroup = await _context.Groups.FirstOrDefaultAsync(g => g.Id == id);
            if (previousGroup is null) throw new NotFoundException("Not found");

            bool roomExists = await _context.Rooms.AnyAsync(r => r.Id == group.RoomId);
            if (!roomExists) throw new NotFoundException("Room not found");

            _mapper.Map(group, previousGroup);
            await _context.SaveChangesAsync();
        }
    }
}
