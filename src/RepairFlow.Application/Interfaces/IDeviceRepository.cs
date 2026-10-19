using RepairFlow.Domain.Entities;

namespace RepairFlow.Application.Interfaces
{
    public interface IDeviceRepository
    {
        Task AddAsync(Device device, CancellationToken ct);
        Task<Device?> GetByIdAsync(int id, CancellationToken ct);
        Task<List<Device>> GetByCustomerIdAsync(int customerId, CancellationToken ct);
        Task<bool> CustomerExistsAsync(int customerId, CancellationToken ct);
        Task<bool> DeviceTypeExistsAsync(int deviceTypeId, CancellationToken ct);
        Task<bool> SerialNumberExistsAsync(string serialNumber, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);

    }
}
