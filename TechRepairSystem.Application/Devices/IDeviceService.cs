using TechRepairSystem.Application.Devices.DTOs;

namespace TechRepairSystem.Application.Devices
{
    public interface IDeviceService
    {
        Task<DeviceDto> CreateAsync(DeviceCreateDto dto);
        Task<DeviceDto?> GetByIdAsync(int id);
        Task<List<DeviceListDto>> GetAllAsync();
        Task<DeviceDto?> UpdateAsync(int id, DeviceUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
