using TechRepairSystem.Application.Common;
using TechRepairSystem.Application.RepairOrders.DTOs;
using TechRepairSystem.Application.RepairOrders.Queries;
using TechRepairSystem.Application.Diagnostics.Dto;
using TechRepairSystem.Application.RepairOrderParts.Dto;
using TechRepairSystem.Application.Histories.DTOs;

namespace TechRepairSystem.Application.RepairOrders;

public interface IRepairOrderService
{
    Task<RepairOrderDto> CreateAsync(RepairOrderCreateDto dto);
    Task<RepairOrderDto> CreateSimpleAsync(RepairOrderSimpleCreateDto dto);
    Task<FullRepairOrderDto?> GetFullOrderAsync(int id);
    Task<FullRepairOrderDto?> GetFullOrderByNamesAsync(RepairOrderSearchDto dto);
    Task<List<FullRepairOrderDto>> SearchOrdersByNamesAsync(string? clientName, string? deviceModel, string? technicianName);



    Task<RepairOrderDto?> GetByIdAsync(int id);
    Task<List<RepairOrderDto>> GetAllAsync();

    Task<RepairOrderDto?> UpdateAsync(int id, RepairOrderUpdateDto dto);
    Task<bool> DeleteAsync(int id);


    Task<PagedResult<RepairOrderDto>> GetPagedAsync(RepairOrderQuery query);


    Task<DiagnosticDto> AddDiagnosticAsync(DiagnosticCreateDto dto);
    Task<IEnumerable<DiagnosticDto>> GetDiagnosticsAsync(int repairOrderId);


    Task<RepairOrderPartDto> AddPartAsync(RepairOrderPartCreateDto dto);
    Task<IEnumerable<RepairOrderPartDto>> GetPartsAsync(int repairOrderId);


    Task<ServiceHistoryDto> AddServiceHistoryAsync(ServiceHistoryCreateDto dto);
    Task<IEnumerable<ServiceHistoryDto>> GetServiceHistoryAsync(int repairOrderId);

    Task<RepairOrderDto?> ChangeStatusAsync(int id, RepairOrderStatusUpdateDto dto);
}
