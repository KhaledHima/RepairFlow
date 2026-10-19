

using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace RepairFlow.Application.DTOs.Devices
{
    public class DeviceDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string DeviceType { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }
    }
}
