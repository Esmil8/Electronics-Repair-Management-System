using Microsoft.AspNetCore.Mvc;
using TechRepairSystem.Application.RepairOrders;
using TechRepairSystem.Application.RepairOrders.DTOs;
using TechRepairSystem.Application.Common;
using TechRepairSystem.Application.RepairOrders.Queries;

namespace TechRepairSystem.API.Controllers;

[ApiController]
[Route("api/repair-orders")]
public class RepairOrderController : ControllerBase
{
    private readonly IRepairOrderService _repairOrderService;

    public RepairOrderController(IRepairOrderService repairOrderService)
    {
        _repairOrderService = repairOrderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _repairOrderService.GetAllAsync();
        return Ok(orders);
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _repairOrderService.GetByIdAsync(id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RepairOrderCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _repairOrderService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] RepairOrderStatusUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _repairOrderService.ChangeStatusAsync(id, dto);

        return updated is null ? NotFound() : Ok(updated);
    }



    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] RepairOrderUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _repairOrderService.UpdateAsync(id, dto);

        return updated is null ? NotFound() : Ok(updated);
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repairOrderService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("paged")]
public async Task<IActionResult> GetPaged([FromQuery] RepairOrderQuery query)
{
    var result = await _repairOrderService.GetPagedAsync(query);
    return Ok(result);
}



}
