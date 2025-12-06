using Microsoft.EntityFrameworkCore;
using TechRepairSystem.Application.Technicians.DTOs;
using TechRepairSystem.Domain.Entities;
using TechRepairSystem.Infrastructure.Persistence;


namespace TechRepairSystem.Application.Technicians
{
    public class TechnicianService : ITechnicianService
    {
        private readonly TechRepairSystemDbContext _context;

        public TechnicianService(TechRepairSystemDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TechnicianDto>> GetAllAsync()
        {
            return await _context.Technicians
                .AsNoTracking()
                .Select(t => new TechnicianDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Phone = t.Phone,
                    Specialty = t.Specialty
                })
                .ToListAsync();
        }

        public async Task<TechnicianDto?> GetByIdAsync(int id)
        {
            var t = await _context.Technicians
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (t is null) return null;

            return new TechnicianDto
            {
                Id = t.Id,
                Name = t.Name,
                Phone = t.Phone,
                Specialty = t.Specialty
            };
        }

        public async Task<TechnicianDto> CreateAsync(TechnicianCreateDto dto)
        {
            var tech = new Technician
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Specialty = dto.Specialty
            };

            _context.Technicians.Add(tech);
            await _context.SaveChangesAsync();

            return new TechnicianDto
            {
                Id = tech.Id,
                Name = tech.Name,
                Phone = tech.Phone,
                Specialty = tech.Specialty
            };
        }

        public async Task<TechnicianDto?> UpdateAsync(int id, TechnicianUpdateDto dto)
        {
            var tech = await _context.Technicians.FirstOrDefaultAsync(x => x.Id == id);
            if (tech is null) return null;

            tech.Name = dto.Name;
            tech.Phone = dto.Phone;
            tech.Specialty = dto.Specialty;

            await _context.SaveChangesAsync();

            return new TechnicianDto
            {
                Id = tech.Id,
                Name = tech.Name,
                Phone = tech.Phone,
                Specialty = tech.Specialty
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tech = await _context.Technicians.FirstOrDefaultAsync(x => x.Id == id);
            if (tech is null) return false;

            _context.Technicians.Remove(tech);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
