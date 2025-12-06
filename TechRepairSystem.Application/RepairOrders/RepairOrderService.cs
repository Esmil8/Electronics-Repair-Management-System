using Microsoft.EntityFrameworkCore;
using TechRepairSystem.Application.RepairOrders.DTOs;
using TechRepairSystem.Domain.Entities;
using TechRepairSystem.Infrastructure.Persistence;
using TechRepairSystem.Application.Common;
using TechRepairSystem.Application.RepairOrders.Queries;

namespace TechRepairSystem.Application.RepairOrders;

public class RepairOrderService : IRepairOrderService
{
    private readonly TechRepairSystemDbContext _context;

    public RepairOrderService(TechRepairSystemDbContext context)
    {
        _context = context;
    }


    public async Task<RepairOrderDto> CreateAsync(RepairOrderCreateDto dto)
    {
        if (!await _context.Clients.AnyAsync(x => x.Id == dto.ClientId))
            throw new Exception($"Client with id {dto.ClientId} not found.");

        if (!await _context.Devices.AnyAsync(x => x.Id == dto.DeviceId))
            throw new Exception($"Device with id {dto.DeviceId} not found.");

        if (!await _context.Technicians.AnyAsync(x => x.Id == dto.TechnicianId))
            throw new Exception($"Technician with id {dto.TechnicianId} not found.");

        if (!Enum.TryParse<RepairOrderStatus>(dto.Status, true, out var statusEnum))
            throw new Exception("Invalid status value.");

        var order = new RepairOrder
        {
            Description = dto.Description,
            EstimatedCost = dto.EstimatedCost,
            Status = statusEnum,
            ClientId = dto.ClientId,
            DeviceId = dto.DeviceId,
            TechnicianId = dto.TechnicianId,
            CreatedAt = DateTime.UtcNow
        };

        _context.RepairOrders.Add(order);
        await _context.SaveChangesAsync();

        return MapToDto(order);
    }


    public async Task<RepairOrderDto?> GetByIdAsync(int id)
    {
        var order = await _context.RepairOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return order is null ? null : MapToDto(order);
    }


    public async Task<List<RepairOrderDto>> GetAllAsync()
    {
        return await _context.RepairOrders
            .AsNoTracking()
            .Select(x => MapToDto(x))
            .ToListAsync();
    }


    public async Task<RepairOrderDto?> UpdateAsync(int id, RepairOrderUpdateDto dto)
    {
        var order = await _context.RepairOrders.FirstOrDefaultAsync(x => x.Id == id);
        if (order is null) return null;

        if (!Enum.TryParse<RepairOrderStatus>(dto.Status, true, out var statusEnum))
            throw new Exception("Invalid status value.");

        if (statusEnum == RepairOrderStatus.Completed && order.ClosedAt is null)
            order.ClosedAt = DateTime.UtcNow;

        order.Description = dto.Description;
        order.EstimatedCost = dto.EstimatedCost;
        order.Status = statusEnum;

        await _context.SaveChangesAsync();

        return MapToDto(order);
    }


    public async Task<bool> DeleteAsync(int id)
    {
        var order = await _context.RepairOrders.FirstOrDefaultAsync(x => x.Id == id);
        if (order is null) return false;

        _context.RepairOrders.Remove(order);
        await _context.SaveChangesAsync();
        return true;
    }


    public async Task<PagedResult<RepairOrderDto>> GetPagedAsync(RepairOrderQuery query)
    {
        
    var baseQuery = _context.RepairOrders
    .Include(x => x.Client)
    .Include(x => x.Technician)
    .Include(x => x.Device)
    .AsQueryable();


if (!string.IsNullOrWhiteSpace(query.Search))
{
    var s = query.Search.ToLower();
    baseQuery = baseQuery.Where(x =>
        x.Description.ToLower().Contains(s) ||
        x.Client.Name.ToLower().Contains(s) ||
        x.Technician.Name.ToLower().Contains(s) ||
        ((x.Device.Brand ?? "") + " " + (x.Device.Model ?? "")).ToLower().Contains(s)
    );
}

        if (!string.IsNullOrWhiteSpace(query.Status))
            baseQuery = baseQuery.Where(x => x.Status.ToString() == query.Status);


        if (query.FromDate.HasValue)
            baseQuery = baseQuery.Where(x => x.CreatedAt >= query.FromDate.Value);

        if (query.ToDate.HasValue)
            baseQuery = baseQuery.Where(x => x.CreatedAt <= query.ToDate.Value);


        if (query.MinCost.HasValue)
            baseQuery = baseQuery.Where(x => x.EstimatedCost >= query.MinCost.Value);

        if (query.MaxCost.HasValue)
            baseQuery = baseQuery.Where(x => x.EstimatedCost <= query.MaxCost.Value);




        int totalCount = await baseQuery.CountAsync();

        var items = await baseQuery

            .OrderByDescending(x => x.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new RepairOrderDto
            {
                Id = x.Id,
                Description = x.Description,
                EstimatedCost = x.EstimatedCost,
                Status = x.Status.ToString(),

                ClientId = x.ClientId,
                ClientName = x.Client.Name,

                TechnicianId = x.TechnicianId,
                TechnicianName = x.Technician.Name,

                DeviceId = x.DeviceId,
                DeviceName = (x.Device.Brand ?? "") + " " + (x.Device.Model ?? ""),

                CreatedAt = x.CreatedAt,
                ClosedAt = x.ClosedAt
            })
            .ToListAsync();


        return new PagedResult<RepairOrderDto>
        {
            Items = items,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalItems = totalCount
        };
    }


    public async Task<RepairOrderDto?> ChangeStatusAsync(int id, RepairOrderStatusUpdateDto dto)
    {
        var order = await _context.RepairOrders.FirstOrDefaultAsync(x => x.Id == id);
        if (order is null) return null;

        if (!Enum.TryParse<RepairOrderStatus>(dto.Status, true, out var newStatus))
            throw new Exception("Invalid status value.");

        switch (order.Status)
        {
            case RepairOrderStatus.Pending:
                if (newStatus != RepairOrderStatus.InProgress &&
                    newStatus != RepairOrderStatus.Cancelled)
                    throw new Exception("Invalid workflow transition from Pending.");
                break;

            case RepairOrderStatus.InProgress:
                if (newStatus != RepairOrderStatus.Completed &&
                    newStatus != RepairOrderStatus.Cancelled)
                    throw new Exception("Invalid workflow transition from InProgress.");
                break;

            case RepairOrderStatus.Completed:
                throw new Exception("A completed order cannot change its status.");

            case RepairOrderStatus.Cancelled:
                throw new Exception("A cancelled order cannot change its status.");
        }

        order.Status = newStatus;

        if (newStatus == RepairOrderStatus.Completed)
            order.ClosedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(order);
    }

private static RepairOrderDto MapToDto(RepairOrder order)
    {
        return new RepairOrderDto
        {
            Id = order.Id,
            Description = order.Description,
            EstimatedCost = order.EstimatedCost,
            Status = order.Status.ToString(),
            ClientId = order.ClientId,
            ClientName = order.Client?.Name ?? "",
            DeviceId = order.DeviceId,
            DeviceName = (order.Device?.Brand ?? "") + " " + (order.Device?.Model ?? ""),
            TechnicianId = order.TechnicianId,
            TechnicianName = order.Technician?.Name ?? "",
            CreatedAt = order.CreatedAt,
            ClosedAt = order.ClosedAt
        };
    }

}
