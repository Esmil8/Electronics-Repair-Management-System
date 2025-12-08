using Microsoft.AspNetCore.Mvc;
using TechRepairSystem.Application.RepairOrders;         
using TechRepairSystem.Application.RepairOrders.DTOs;     
using TechRepairSystem.Application.RepairOrders.Queries; 
using TechRepairSystem.Application.Common;              
using TechRepairSystem.Application.Diagnostics.Dto;      
using TechRepairSystem.Application.RepairOrderParts.Dto; 
using TechRepairSystem.Application.Histories.DTOs;     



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



    [HttpPost("{id:int}/diagnostics")]
    public async Task<IActionResult> AddDiagnostic(int id, [FromBody] DiagnosticCreateDto dto)
    {
        if (id != dto.RepairOrderId) return BadRequest("RepairOrderId mismatch.");
        var created = await _repairOrderService.AddDiagnosticAsync(dto);
        return CreatedAtAction(nameof(GetDiagnostics), new { id = dto.RepairOrderId }, created);
    }



    [HttpGet("{id:int}/diagnostics")]
    public async Task<IActionResult> GetDiagnostics(int id)
    {
        var list = await _repairOrderService.GetDiagnosticsAsync(id);
        return Ok(list);
    }


    [HttpPost("simple")]
public async Task<IActionResult> CreateSimple([FromBody] RepairOrderSimpleCreateDto dto)
{
    var result = await _repairOrderService.CreateSimpleAsync(dto);
    return Ok(result);
}


[HttpGet("{id:int}/full")]
public async Task<IActionResult> GetFullOrder(int id)
{
    var result = await _repairOrderService.GetFullOrderAsync(id);

    if (result == null)
        return NotFound();

    return Ok(result);
}


[HttpGet("search")]
public async Task<IActionResult> Search([FromQuery] string? clientName, [FromQuery] string? deviceModel, [FromQuery] string? technicianName)
{
    var orders = await _repairOrderService.SearchOrdersByNamesAsync(clientName, deviceModel, technicianName);
    return Ok(orders);
}



[HttpPost("search-by-names")]
public async Task<IActionResult> GetFullOrderByNames([FromBody] RepairOrderSearchDto dto)
{
    var order = await _repairOrderService.GetFullOrderByNamesAsync(dto);
    if (order == null)
        return NotFound(new { message = "Order not found with provided names." });

    return Ok(order);
}



    [HttpPost("{id:int}/parts")]
    public async Task<IActionResult> AddPart(int id, [FromBody] RepairOrderPartCreateDto dto)
    {
        if (id != dto.RepairOrderId) return BadRequest("RepairOrderId mismatch.");
        var created = await _repairOrderService.AddPartAsync(dto);
        return CreatedAtAction(nameof(GetParts), new { id = dto.RepairOrderId }, created);
    }

    [HttpGet("{id:int}/parts")]
    public async Task<IActionResult> GetParts(int id)
    {
        var list = await _repairOrderService.GetPartsAsync(id);
        return Ok(list);
    }


    [HttpPost("{id:int}/history")]
    public async Task<IActionResult> AddHistory(int id, [FromBody] ServiceHistoryCreateDto dto)
    {
        if (id != dto.RepairOrderId) return BadRequest("RepairOrderId mismatch.");
        var created = await _repairOrderService.AddServiceHistoryAsync(dto);
        return CreatedAtAction(nameof(GetServiceHistory), new { id = dto.RepairOrderId }, created);
    }



    [HttpGet("{id:int}/history")]
public async Task<IActionResult> GetServiceHistory(int id)
{
    var list = await _repairOrderService.GetServiceHistoryAsync(id);
    return Ok(list);
} 

[HttpGet("paged")]
public async Task<IActionResult> GetPaged([FromQuery] RepairOrderQuery query)
{
    var result = await _repairOrderService.GetPagedAsync(query);
    return Ok(result);
}

}

