using System.ComponentModel.DataAnnotations;


namespace RepairFlow.Application.DTOs.Devices
{
    public class CreateDeviceDto
    {
        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        public int DeviceTypeId { get; set; }

        [Required, MaxLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Model { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? SerialNumber { get; set; }
    }
}
