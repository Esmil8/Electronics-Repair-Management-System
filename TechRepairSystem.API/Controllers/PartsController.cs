using Microsoft.AspNetCore.Mvc;
using TechRepairSystem.Application.Parts;
using TechRepairSystem.Application.Parts.DTOs;

namespace TechRepairSystem.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class PartsController : ControllerBase
{
    private readonly PartService _partService;

    public PartsController(PartService partService)
    {
        _partService = partService;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var parts = await _partService.GetAllAsync();
        return Ok(parts);
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PartCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Part name is required.");

        var created = await _partService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }
}
