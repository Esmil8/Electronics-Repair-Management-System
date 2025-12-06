using Microsoft.AspNetCore.Mvc;
using TechRepairSystem.Application.Technicians;
using TechRepairSystem.Application.Technicians.DTOs;

namespace TechRepairSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TechniciansController : ControllerBase
    {
        private readonly ITechnicianService _service;

        public TechniciansController(ITechnicianService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tech = await _service.GetByIdAsync(id);
            if (tech is null) return NotFound();
            return Ok(tech);
        }


        [HttpPost]
        public async Task<IActionResult> Create(TechnicianCreateDto dto)
        {
            var tech = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = tech.Id }, tech);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TechnicianUpdateDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (updated is null) return NotFound();
            return Ok(updated);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
