using AutoMapper;
using CourseBackendAPI.DTOs.GroupDTOs;
using CourseBackendAPI.DTOs.RoomDTOs;
using CourseBackendAPI.Models;

namespace CourseBackendAPI.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Room, RoomUIDTO>()
                .ForMember(dest => dest.GroupCount,
                    opt => opt.MapFrom(src => src.Groups == null ? 0 : src.Groups.Count));
            CreateMap<RoomCreateDTO, Room>();
            CreateMap<RoomUpdateDTO, Room>();

            CreateMap<Group, GroupUIDTO>()
                .ForMember(dest => dest.RoomName,
                    opt => opt.MapFrom(src => src.Room != null ? src.Room.Name : null));
            CreateMap<GroupCreateDTO, Group>();
            CreateMap<GroupUpdateDTO, Group>();
        }
    }
}
