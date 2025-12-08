using Microsoft.EntityFrameworkCore;
using TechRepairSystem.Domain.Entities;
using TechRepairSystem.Infrastructure.Persistence;
using TechRepairSystem.Application.Common;
using TechRepairSystem.Application.RepairOrders.Queries;
using TechRepairSystem.Application.Diagnostics.Dto;
using TechRepairSystem.Application.Histories.DTOs;
using RepairOrdersDtos = TechRepairSystem.Application.RepairOrders.DTOs;
using TechRepairSystem.Application.RepairOrders.DTOs;

using RepairPartsDtos = TechRepairSystem.Application.RepairOrderParts.Dto;

namespace TechRepairSystem.Application.RepairOrders
{
    public class RepairOrderService : IRepairOrderService
    {
        private readonly TechRepairSystemDbContext _context;

        public RepairOrderService(TechRepairSystemDbContext context)
        {
            _context = context;
        }



        public async Task<RepairOrdersDtos.RepairOrderDto> CreateAsync(RepairOrdersDtos.RepairOrderCreateDto dto)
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

            await _context.RepairOrders.AddAsync(order);
            await _context.SaveChangesAsync();

        
            await AddHistoryAsync(order.Id, "Created Order");

            return MapToDto(order);
        }



        public async Task<RepairOrderDto> CreateSimpleAsync(RepairOrderSimpleCreateDto dto)
{

    var client = await _context.Clients
        .FirstOrDefaultAsync(c => c.Name == dto.ClientName);

    if (client == null)
        throw new Exception($"Client '{dto.ClientName}' not found.");


    var device = await _context.Devices
        .FirstOrDefaultAsync(d => d.Model == dto.DeviceModel);

    if (device == null)
        throw new Exception($"Device '{dto.DeviceModel}' not found.");


    var technician = await _context.Technicians
        .FirstOrDefaultAsync(t => t.Name == dto.TechnicianName);

    if (technician == null)
        throw new Exception($"Technician '{dto.TechnicianName}' not found.");


    var repairOrder = new RepairOrder
    {
        Description = dto.IssueDescription,
        EstimatedCost = dto.EstimatedCost,
        Status = RepairOrderStatus.Pending,
        ClientId = client.Id,
        DeviceId = device.Id,
        TechnicianId = technician.Id,
        CreatedAt = DateTime.UtcNow
    };

    _context.RepairOrders.Add(repairOrder);
    await _context.SaveChangesAsync();


    return new RepairOrderDto
    {
        Id = repairOrder.Id,
        Description = repairOrder.Description,
        EstimatedCost = repairOrder.EstimatedCost,
        Status = repairOrder.Status.ToString(),

        ClientId = client.Id,
        DeviceId = device.Id,
        TechnicianId = technician.Id,

        ClientName = client.Name,
        TechnicianName = technician.Name,
        DeviceName = device.Brand,
        DeviceModel = device.Model,

        CreatedAt = repairOrder.CreatedAt,
        ClosedAt = repairOrder.ClosedAt
    };
}




        public async Task<RepairOrdersDtos.RepairOrderDto?> GetByIdAsync(int id)
        {
            var order = await _context.RepairOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            return order is null ? null : MapToDto(order);
        }


        public async Task<List<RepairOrdersDtos.RepairOrderDto>> GetAllAsync()
        {
            return await _context.RepairOrders
                .AsNoTracking()
                .Select(x => MapToDto(x))
                .ToListAsync();
        }

        public async Task<FullRepairOrderDto?> GetFullOrderAsync(int id)
{
    var order = await _context.RepairOrders
        .Include(r => r.Client)
        .Include(r => r.Device)
        .Include(r => r.Technician)
        .Include(r => r.History)
        .FirstOrDefaultAsync(r => r.Id == id);

    if (order == null)
        return null;

    return new FullRepairOrderDto
    {
        Id = order.Id,
        Description = order.Description,
        EstimatedCost = order.EstimatedCost,
        Status = order.Status.ToString(),
        CreatedAt = order.CreatedAt,
        ClosedAt = order.ClosedAt,

        Client = new ClientInfoDto
        {
            Id = order.Client.Id,
            Name = order.Client.Name,
            Phone = order.Client.Phone
        },


        Device = new DeviceInfoDto
        {
            Id = order.Device.Id,
            Brand = order.Device.Brand,
            Model = order.Device.Model,
            SerialNumber = order.Device.SerialNumber
        },


        Technician = new TechnicianInfoDto
        {
            Id = order.Technician.Id,
            Name = order.Technician.Name
        },

        History = order.History
            .OrderBy(h => h.CreatedAt)
            .Select(h => new RepairOrderHistoryDto
            {
                Action = h.Action,
                CreatedAt = h.CreatedAt
            })
            .ToList()
    };
}


public async Task<FullRepairOrderDto?> GetFullOrderByNamesAsync(RepairOrderSearchDto dto)
{
    var order = await _context.RepairOrders
        .Include(r => r.Client)
        .Include(r => r.Device)
        .Include(r => r.Technician)
        .Include(r => r.History)
        .FirstOrDefaultAsync(r =>
            r.Client.Name == dto.ClientName &&
            r.Device.Model == dto.DeviceModel &&
            r.Technician.Name == dto.TechnicianName);

    if (order == null) return null;

    return new FullRepairOrderDto
    {
        Id = order.Id,
        Description = order.Description,
        EstimatedCost = order.EstimatedCost,
        Status = order.Status.ToString(),

        ClientName = order.Client.Name,
        ClientPhone = order.Client.Phone,
        ClientEmail = order.Client.Email,

        TechnicianName = order.Technician.Name,
        TechnicianSpecialty = order.Technician.Specialty,

        DeviceBrand = order.Device.Brand,
        DeviceModel = order.Device.Model,
        DeviceSerialNumber = order.Device.SerialNumber,

        CreatedAt = order.CreatedAt,
        ClosedAt = order.ClosedAt,

        History = order.History.Select(h => new RepairOrderHistoryDto
        {
            Id = h.Id,
            Action = h.Action,
            CreatedAt = h.CreatedAt
        }).ToList()
    };
}


private FullRepairOrderDto MapToFullDto(RepairOrder order)
{
    return new FullRepairOrderDto
    {
        Id = order.Id,
        Description = order.Description,
        EstimatedCost = order.EstimatedCost,
        Status = order.Status.ToString(),
        CreatedAt = order.CreatedAt,
        ClosedAt = order.ClosedAt,


        Client = new ClientInfoDto
        {
            Id = order.Client.Id,
            Name = order.Client.Name,
            Phone = order.Client.Phone,
            Email = order.Client.Email
        },
        Device = new DeviceInfoDto
        {
            Id = order.Device.Id,
            Brand = order.Device.Brand,
            Model = order.Device.Model,
            SerialNumber = order.Device.SerialNumber
        },
        Technician = new TechnicianInfoDto
        {
            Id = order.Technician.Id,
            Name = order.Technician.Name,
            Specialty = order.Technician.Specialty,
            Phone = order.Technician.Phone
        },

    
        ClientName = order.Client.Name,
        ClientPhone = order.Client.Phone,
        ClientEmail = order.Client.Email,
        TechnicianName = order.Technician.Name,
        TechnicianSpecialty = order.Technician.Specialty,
        DeviceBrand = order.Device.Brand,
        DeviceModel = order.Device.Model,
        DeviceSerialNumber = order.Device.SerialNumber,
        History = order.History.Select(h => new RepairOrderHistoryDto
        {
            Id = h.Id,
            Action = h.Action,
            CreatedAt = h.CreatedAt
        }).ToList()
    };
}




public async Task<List<FullRepairOrderDto>> SearchOrdersByNamesAsync(string? clientName, string? deviceModel, string? technicianName)
{
    var query = _context.RepairOrders
        .Include(r => r.Client)
        .Include(r => r.Device)
        .Include(r => r.Technician)
        .Include(r => r.History)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(clientName))
        query = query.Where(r => r.Client.Name.Contains(clientName));

    if (!string.IsNullOrWhiteSpace(deviceModel))
        query = query.Where(r => r.Device.Model.Contains(deviceModel));

    if (!string.IsNullOrWhiteSpace(technicianName))
        query = query.Where(r => r.Technician.Name.Contains(technicianName));

    var orders = await query.ToListAsync();

    return orders.Select(MapToFullDto).ToList();
}





        public async Task<RepairOrdersDtos.RepairOrderDto?> UpdateAsync(int id, RepairOrdersDtos.RepairOrderUpdateDto dto)
        {
            var order = await _context.RepairOrders.FirstOrDefaultAsync(x => x.Id == id);
            if (order is null) return null;

            if (!Enum.TryParse<RepairOrderStatus>(dto.Status, true, out var statusEnum))
                throw new Exception("Invalid status value.");

            order.Description = dto.Description;
            order.EstimatedCost = dto.EstimatedCost;
            order.Status = statusEnum;

            if (statusEnum == RepairOrderStatus.Completed && order.ClosedAt is null)
                order.ClosedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(order);
        }

        public async Task UpdateStatusAsync(int id, RepairOrderStatusUpdateDto dto)
{
    var repairOrder = await _context.RepairOrders
        .FirstOrDefaultAsync(ro => ro.Id == id);

    if (repairOrder == null)
        throw new Exception("Repair order not found.");

    if (!Enum.TryParse<RepairOrderStatus>(dto.Status, ignoreCase: true, out var newStatus))
        throw new Exception($"Invalid status: {dto.Status}");

    repairOrder.Status = newStatus; 
    await _context.SaveChangesAsync();
}



        public async Task<DiagnosticDto> AddDiagnosticAsync(DiagnosticCreateDto dto)
        {
            var order = await _context.RepairOrders.FirstOrDefaultAsync(x => x.Id == dto.RepairOrderId);
            if (order is null)
                throw new Exception($"RepairOrder {dto.RepairOrderId} not found.");

            var diagnostic = new Diagnostic
            {
                RepairOrderId = dto.RepairOrderId,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Diagnostics.AddAsync(diagnostic);
            await _context.SaveChangesAsync();
            await AddHistoryAsync(diagnostic.RepairOrderId, "Its added a diagnistic");

            return new DiagnosticDto
            {
                Id = diagnostic.Id,
                RepairOrderId = diagnostic.RepairOrderId,
                Description = diagnostic.Description,
                CreatedAt = diagnostic.CreatedAt
            };
        }



        public async Task<IEnumerable<DiagnosticDto>> GetDiagnosticsAsync(int repairOrderId)
        {
            return await _context.Diagnostics
                .AsNoTracking()
                .Where(d => d.RepairOrderId == repairOrderId)
                .Select(d => new DiagnosticDto
                {
                    Id = d.Id,
                    RepairOrderId = d.RepairOrderId,
                    Description = d.Description,
                    CreatedAt = d.CreatedAt
                })
                .ToListAsync();
        }



        public async Task<RepairOrdersDtos.RepairOrderPartDto> AddPartAsync(RepairPartsDtos.RepairOrderPartCreateDto dto)
{
    var order = await _context.RepairOrders.FirstOrDefaultAsync(x => x.Id == dto.RepairOrderId);
    if (order is null) throw new Exception($"RepairOrder {dto.RepairOrderId} not found.");

    var part = await _context.Parts.FirstOrDefaultAsync(x => x.Id == dto.PartId);
    if (part is null) throw new Exception($"Part {dto.PartId} not found.");


    var existing = await _context.RepairOrderParts
        .FirstOrDefaultAsync(rp => rp.RepairOrderId == dto.RepairOrderId && rp.PartId == dto.PartId);

    if (existing != null)
    {
    
        existing.Quantity += dto.Quantity;
    }
    else
    {

        var ropart = new RepairOrderPart
        {
            RepairOrderId = dto.RepairOrderId,
            PartId = dto.PartId,
            Quantity = dto.Quantity
        };
        await _context.RepairOrderParts.AddAsync(ropart);
    }

    await _context.SaveChangesAsync();


    await AddHistoryAsync(dto.RepairOrderId, $"Se agregaron {dto.Quantity} {part.Name}(s)");


    var roPartDto = existing ?? await _context.RepairOrderParts
        .AsNoTracking()
        .FirstOrDefaultAsync(rp => rp.RepairOrderId == dto.RepairOrderId && rp.PartId == dto.PartId);

    return new RepairOrdersDtos.RepairOrderPartDto
    {
        Id = roPartDto!.Id,
        RepairOrderId = roPartDto.RepairOrderId,
        PartId = roPartDto.PartId,
        PartName = part.Name,
        Quantity = roPartDto.Quantity
    };
}



    public async Task<IEnumerable<RepairOrdersDtos.RepairOrderPartDto>> GetPartsAsync(int repairOrderId)
{
    return await _context.RepairOrderParts
        .AsNoTracking()
        .Where(rp => rp.RepairOrderId == repairOrderId)
        .Join(_context.Parts,
            rp => rp.PartId,
            p => p.Id,
            (rp, p) => new RepairOrdersDtos.RepairOrderPartDto
            {
                
                RepairOrderId = rp.RepairOrderId,
                PartId = p.Id,
                PartName = p.Name,
                Quantity = rp.Quantity
            })
        .ToListAsync();
}



        public async Task<ServiceHistoryDto> AddServiceHistoryAsync(ServiceHistoryCreateDto dto)
        {
            var order = await _context.RepairOrders.FirstOrDefaultAsync(x => x.Id == dto.RepairOrderId);
            if (order is null)
                throw new Exception($"RepairOrder {dto.RepairOrderId} not found.");

            var history = new ServiceHistory
            {
                RepairOrderId = dto.RepairOrderId,
                Action = dto.Action,
                CreatedAt = DateTime.UtcNow
            };

            await _context.ServiceHistories.AddAsync(history);
            await _context.SaveChangesAsync();

            return MapToServiceHistoryDto(history);
        }

        public async Task<IEnumerable<ServiceHistoryDto>> GetServiceHistoryAsync(int repairOrderId)
        {
            return await _context.ServiceHistories
                .AsNoTracking()
                .Where(s => s.RepairOrderId == repairOrderId)
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => MapToServiceHistoryDto(s))
                .ToListAsync();
        }

        private static ServiceHistoryDto MapToServiceHistoryDto(ServiceHistory history)
        {
            return new ServiceHistoryDto
            {
                Id = history.Id,
                RepairOrderId = history.RepairOrderId,
                Action = history.Action,
                CreatedAt = history.CreatedAt
            };
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _context.RepairOrders.FirstOrDefaultAsync(x => x.Id == id);
            if (order is null) return false;

            _context.RepairOrders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<PagedResult<RepairOrdersDtos.RepairOrderDto>> GetPagedAsync(RepairOrderQuery query)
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
                .Select(x => MapToDto(x))
                .ToListAsync();

            return new PagedResult<RepairOrdersDtos.RepairOrderDto>
            {
                Items = items,
                Page = query.Page,
                PageSize = query.PageSize,
                TotalItems = totalCount
            };
        }   

        private async Task AddHistoryAsync(int repairOrderId, string action)
{
    var history = new ServiceHistory
    {
        RepairOrderId = repairOrderId,
        Action = action,
        CreatedAt = DateTime.UtcNow
    };
    await _context.ServiceHistories.AddAsync(history);
    await _context.SaveChangesAsync();
}



        public async Task<RepairOrdersDtos.RepairOrderDto?> ChangeStatusAsync(int id, RepairOrdersDtos.RepairOrderStatusUpdateDto dto)
        {
    
            var order = await _context.RepairOrders.FirstOrDefaultAsync(x => x.Id == id);
            if (order is null) return null;

        
            if (!Enum.TryParse<RepairOrderStatus>(dto.Status, true, out var newStatus))
                throw new ArgumentException("Invalid status value.", nameof(dto.Status));

        
            var validTransitions = new Dictionary<RepairOrderStatus, RepairOrderStatus[]>
            {
                { RepairOrderStatus.Pending, new[] { RepairOrderStatus.InProgress, RepairOrderStatus.Cancelled } },
                { RepairOrderStatus.InProgress, new[] { RepairOrderStatus.Completed, RepairOrderStatus.Cancelled } }
            };

        
            if (order.Status == RepairOrderStatus.Completed || order.Status == RepairOrderStatus.Cancelled)
                throw new InvalidOperationException($"A {order.Status} order cannot change its status.");

        
            if (!validTransitions[order.Status].Contains(newStatus))
                throw new InvalidOperationException($"Invalid workflow transition from {order.Status} to {newStatus}.");

        
            order.Status = newStatus;

        
            if (newStatus == RepairOrderStatus.Completed)
                order.ClosedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await AddHistoryAsync(order.Id, $"Status change to {newStatus}");

        
            return MapToDto(order);
        }



        
        private static RepairOrdersDtos.RepairOrderDto MapToDto(RepairOrder order)
        {
            return new RepairOrdersDtos.RepairOrderDto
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
}