using System.Collections.Generic;
using System.Threading.Tasks;
using TechRepairSystem.Application.Technicians.DTOs;

namespace TechRepairSystem.Application.Technicians
{
    public interface ITechnicianService
    {
        Task<IEnumerable<TechnicianDto>> GetAllAsync();
        Task<TechnicianDto?> GetByIdAsync(int id);
        Task<TechnicianDto> CreateAsync(TechnicianCreateDto dto);
        Task<TechnicianDto?> UpdateAsync(int id, TechnicianUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
