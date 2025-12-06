using Microsoft.EntityFrameworkCore;
using TechRepairSystem.Application.Devices.DTOs;
using TechRepairSystem.Domain.Entities;
using TechRepairSystem.Infrastructure.Persistence;

namespace TechRepairSystem.Application.Devices
{
    public class DeviceService : IDeviceService
    {
        private readonly TechRepairSystemDbContext _context;

        public DeviceService(TechRepairSystemDbContext context)
        {
            _context = context;
        }

        public async Task<DeviceDto> CreateAsync(DeviceCreateDto dto)
        {
            var device = new Device
            {
                Brand = dto.Brand,
                Model = dto.Model,
                SerialNumber = dto.SerialNumber,
                ClientId = dto.ClientId
            };

            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            return new DeviceDto
            {
                Id = device.Id,
                Brand = device.Brand,
                Model = device.Model,
                SerialNumber = device.SerialNumber,
                ClientId = device.ClientId
            };
        }

        public async Task<DeviceDto?> GetByIdAsync(int id)
        {
            var device = await _context.Devices
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (device is null) return null;

            return new DeviceDto
            {
                Id = device.Id,
                Brand = device.Brand,
                Model = device.Model,
                SerialNumber = device.SerialNumber,
                ClientId = device.ClientId
            };
        }

        public async Task<List<DeviceListDto>> GetAllAsync()
        {
            return await _context.Devices
                .AsNoTracking()
                .Select(x => new DeviceListDto
                {
                    Id = x.Id,
                    Brand = x.Brand,
                    Model = x.Model,
                    SerialNumber = x.SerialNumber,
                    ClientId = x.ClientId
                })
                .ToListAsync();
        }

        public async Task<DeviceDto?> UpdateAsync(int id, DeviceUpdateDto dto)
        {
            var device = await _context.Devices.FirstOrDefaultAsync(x => x.Id == id);

            if (device is null) return null;

            device.Brand = dto.Brand;
            device.Model = dto.Model;
            device.SerialNumber = dto.SerialNumber;
            device.ClientId = dto.ClientId;

            await _context.SaveChangesAsync();

            return new DeviceDto
            {
                Id = device.Id,
                Brand = device.Brand,
                Model = device.Model,
                SerialNumber = device.SerialNumber,
                ClientId = device.ClientId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var device = await _context.Devices.FirstOrDefaultAsync(x => x.Id == id);

            if (device is null) return false;

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
