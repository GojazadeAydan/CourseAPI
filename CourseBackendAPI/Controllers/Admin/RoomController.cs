using CourseBackendAPI.DTOs.RoomDTOs;
using CourseBackendAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseBackendAPI.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;
        public RoomController(IRoomService roomService)
        {
            _roomService= roomService;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoomCreateDTO request )
        {
            await _roomService.CreateAsync(request);
            return Ok();
        }
        [HttpPut ("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] RoomUpdateDTO request)
        {
            await _roomService.UpdateAsync(id, request);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                await _roomService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
               return NotFound();
            }
        }
    }
}
