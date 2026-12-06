using System.Security.Claims;
using BookingApi.Dtos;
using BookingApi.Exceptions;
using BookingApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApi.Controllers
{
    [ApiController]
    [Route("services")]
    public class ServicesController : ControllerBase
    {
        private readonly IServicesService _servicesService;
        public ServicesController(IServicesService servicesService)
        {
            _servicesService = servicesService;
        }
        private int GetCurrentUserId()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int result)) { throw new UnauthorizedException("Unauthorized"); }
            return result;
        }
        [HttpGet]
        public async Task<ActionResult<List<ServiceDto>>> Get()
        {
            var services = await _servicesService.GetAllAsync();
            return Ok(services);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ServiceDto>> GetById([FromRoute] int id)
        {
            var service = await _servicesService.GetByIdAsync(id);
            return Ok(service);
        }
        [Authorize(Roles = "Master")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateServiceDto dto)
        {
            int masterId = GetCurrentUserId();
            var created = await _servicesService.CreateAsync(masterId, dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        [Authorize(Roles = "Master")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, CreateServiceDto dto)
        {
            int masterId = GetCurrentUserId();
            var updated = await _servicesService.UpdateAsync(id, masterId, dto);
            return Ok(updated);
        }
        [Authorize(Roles = "Master")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            int masterId = GetCurrentUserId();
            await _servicesService.DeleteAsync(id, masterId);
            return NoContent();
        }
    }
}   