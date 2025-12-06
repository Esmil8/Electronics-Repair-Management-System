using Microsoft.EntityFrameworkCore;
using TechRepairSystem.Application.Clients.Interfaces;
using TechRepairSystem.Application.Clients.Dtos;
using TechRepairSystem.Domain.Entities;
using TechRepairSystem.Infrastructure.Persistence;

namespace TechRepairSystem.Application.Clients
{
    public class ClientService : IClientService
    {
        private readonly TechRepairSystemDbContext _context;

        public ClientService(TechRepairSystemDbContext context)
        {
            _context = context;
        }

        public async Task<ClientResponse> CreateAsync(ClientRequest request)
        {
            var client = new Client
            {
                Name = request.Name,
                Phone = request.Phone,
                Email = request.Email
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return new ClientResponse
            {
                Id = client.Id,
                Name = client.Name,
                Phone = client.Phone,
                Email = client.Email
            };
        }

        public async Task<ClientResponse?> GetByIdAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return null;

            return new ClientResponse
            {
                Id = client.Id,
                Name = client.Name,
                Phone = client.Phone,
                Email = client.Email
            };
        }

        

        public async Task<IEnumerable<ClientResponse>> GetAllAsync()
        {
            return await _context.Clients
                .Select(c => new ClientResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.Phone,
                    Email = c.Email
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ClientResponse>> SearchByNameAsync(string name)
        {
            return await _context.Clients
                .Where(c => EF.Functions.Like(c.Name, $"%{name}%"))
                .Select(c => new ClientResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.Phone,
                    Email = c.Email
                })
                .ToListAsync();
        }


        public async Task<ClientResponse?> UpdateAsync(int id, ClientUpdateRequest request)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return null;

            client.Name = request.Name;
            client.Phone = request.Phone;
            client.Email = request.Email;

            await _context.SaveChangesAsync();

            return new ClientResponse
            {
                Id = client.Id,
                Name = client.Name,
                Phone = client.Phone,
                Email = client.Email
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return false;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
