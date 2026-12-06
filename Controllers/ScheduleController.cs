using System.Security.Claims;
using BookingApi.Dtos;
using BookingApi.Exceptions;
using BookingApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApi.Controllers
{
    [ApiController]
    [Route("schedules")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;
        public ScheduleController(IScheduleService schedulesService)
        {
            _scheduleService = schedulesService;
        }
        private int GetCurrentUserId()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int result)) { throw new UnauthorizedException("Unauthorized"); }
            return result;
        }
        [HttpGet]
        public async Task<ActionResult<List<ScheduleDto>>> Get([FromQuery] int? masterId)
        {
            var schedule = await _scheduleService.GetAsync(masterId);
            return Ok(schedule);
        }
        [Authorize(Roles = "Master")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateScheduleDto dto)
        {
            int masterId = GetCurrentUserId();
            var created = await _scheduleService.CreateAsync(masterId, dto);
            return CreatedAtAction(nameof(Get), new { masterId = created.MasterId }, created);
        }
        [Authorize(Roles = "Master")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, CreateScheduleDto dto)
        {
            int masterId = GetCurrentUserId();
            var updated = await _scheduleService.UpdateAsync(id, masterId, dto);
            return Ok(updated);
        }
        [Authorize(Roles = "Master")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            int masterId = GetCurrentUserId();
            await _scheduleService.DeleteAsync(id, masterId);
            return NoContent();
        }
    }
}   