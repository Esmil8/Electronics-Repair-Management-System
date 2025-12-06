using TechRepairSystem.Application.RepairOrders.DTOs;
using TechRepairSystem.Application.Common;
namespace TechRepairSystem.Application.RepairOrders;
using TechRepairSystem.Application.RepairOrders.Queries;

public interface IRepairOrderService
{
    Task<RepairOrderDto> CreateAsync(RepairOrderCreateDto dto);
    Task<RepairOrderDto?> GetByIdAsync(int id);
    Task<List<RepairOrderDto>> GetAllAsync();
    Task<RepairOrderDto?> UpdateAsync(int id, RepairOrderUpdateDto dto);
    Task<RepairOrderDto?> ChangeStatusAsync(int id, RepairOrderStatusUpdateDto dto);

    Task<bool> DeleteAsync(int id);
    Task<PagedResult<RepairOrderDto>> GetPagedAsync(RepairOrderQuery query);
    
}
