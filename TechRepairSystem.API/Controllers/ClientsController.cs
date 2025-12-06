using Microsoft.AspNetCore.Mvc;
using TechRepairSystem.Application.Clients.Dtos;
using TechRepairSystem.Application.Clients.Interfaces;

namespace TechRepairSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _clientService.GetAllAsync();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _clientService.GetByIdAsync(id);
            if (client == null) return NotFound();
            return Ok(client);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchByName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("The 'name' query parameter is required.");

            if (name.Length > 120)
                return BadRequest("The 'name' cannot exceed 120 characters.");

            var clients = await _clientService.SearchByNameAsync(name);
            return Ok(clients);
        }


        [HttpPost]
        public async Task<IActionResult> Create(ClientRequest request)
        {
            var client = await _clientService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ClientUpdateRequest request)
        {
            var client = await _clientService.UpdateAsync(id, request);
            if (client == null) return NotFound();
            return Ok(client);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _clientService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
