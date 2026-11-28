using CourseBackendAPI.DTOs.RoomDTOs;
using CourseBackendAPI.Models;

namespace CourseBackendAPI.Services.Interfaces
{
    public interface IRoomService
    {
        Task CreateAsync(RoomCreateDTO room);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, RoomUpdateDTO room);
        Task<RoomUIDTO> GetByIdAsync(int id);
        Task<IEnumerable<RoomUIDTO>> GetAllAsync();
        Task<IEnumerable<RoomUIDTO>> SearchAsync(string name);
        Task<IEnumerable<RoomUIDTO>> SortByCapacityAsync(string key);
    }
}
