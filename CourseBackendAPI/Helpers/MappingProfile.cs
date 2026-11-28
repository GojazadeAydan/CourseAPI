using AutoMapper;
using CourseBackendAPI.DTOs.RoomDTOs;
using CourseBackendAPI.Models;

namespace CourseBackendAPI.Helpers
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<Room, RoomUIDTO>();
            CreateMap<RoomCreateDTO,Room>();
            CreateMap <RoomUpdateDTO,Room>();
        }
    }
}
