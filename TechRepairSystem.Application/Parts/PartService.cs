using Microsoft.EntityFrameworkCore;
using TechRepairSystem.Application.Parts.DTOs;
using TechRepairSystem.Domain.Entities;
using TechRepairSystem.Infrastructure.Persistence;

namespace TechRepairSystem.Application.Parts;

public class PartService
{
    private readonly TechRepairSystemDbContext _context;

    public PartService(TechRepairSystemDbContext context)
    {
        _context = context;
    }

    public async Task<PartDto> CreateAsync(PartCreateDto dto)
    {
        var part = new Part
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.Parts.Add(part);
        await _context.SaveChangesAsync();

        return new PartDto
        {
            Id = part.Id,
            Name = part.Name,
            Description = part.Description
        };
    }


    public async Task<List<PartDto>> GetAllAsync()
    {
        return await _context.Parts
            .Select(p => new PartDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description
            })
            .ToListAsync();
    }
}
