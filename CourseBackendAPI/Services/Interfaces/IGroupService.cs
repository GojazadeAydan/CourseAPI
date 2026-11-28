using CourseBackendAPI.DTOs.GroupDTOs;

namespace CourseBackendAPI.Services.Interfaces
{
    public interface IGroupService
    {
        Task CreateAsync(GroupCreateDTO group);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, GroupUpdateDTO group);
        Task<GroupUIDTO> GetByIdAsync(int id);
        Task<IEnumerable<GroupUIDTO>> GetAllAsync();
        Task<IEnumerable<GroupUIDTO>> SearchAsync(string name);
    }
}
