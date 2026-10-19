using RepairFlow.Application.DTOs.Devices;

namespace RepairFlow.Application.Interfaces
{
    public interface IDeviceService
    {
        Task<DeviceDto> CreateAsync(CreateDeviceDto dto, CancellationToken ct);
        Task<DeviceDto?> GetByIdAsync(int id, CancellationToken ct);
        Task<List<DeviceDto>> GetByCustomerAsync(int customerId, CancellationToken ct);
    }
}
