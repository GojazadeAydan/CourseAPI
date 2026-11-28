using CourseBackendAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseBackendAPI.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;
        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _roomService.GetAllAsync();
            return Ok(rooms);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var room = await _roomService.GetByIdAsync(id);
                return Ok(room);
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            var rooms = await _roomService.SearchAsync(name);
            return Ok(rooms);
        }
        [HttpGet]
        public async Task<IActionResult> SortByCapacity([FromQuery] string key)
        {
            try
            {
                var rooms = await _roomService.SortByCapacityAsync(key);
                return Ok(rooms);
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }
    }
}
