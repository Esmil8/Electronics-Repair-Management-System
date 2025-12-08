using Microsoft.AspNetCore.Mvc;
using TechRepairSystem.Application.Devices;
using TechRepairSystem.Application.Devices.DTOs;

namespace TechRepairSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : ControllerBase
    {

        private readonly IDeviceService _deviceService;

        public DevicesController(IDeviceService deviceService)
        {
            _deviceService = deviceService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var devices = await _deviceService.GetAllAsync();
            return Ok(devices);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var device = await _deviceService.GetByIdAsync(id);
            if (device is null) return NotFound();
            return Ok(device);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DeviceCreateDto dto)
        {
            var created = await _deviceService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] DeviceUpdateDto dto)
        {
            var updated = await _deviceService.UpdateAsync(id, dto);
            if (updated is null) return NotFound();
            return Ok(updated);
        }



        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _deviceService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
