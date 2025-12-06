namespace TechRepairSystem.Application.Devices.DTOs
{
    public class DeviceUpdateDto
    {
        public required string Brand { get; set; }
        public required string Model { get; set; }
        public required string SerialNumber { get; set; }
        public int ClientId { get; set; }
    }
}
