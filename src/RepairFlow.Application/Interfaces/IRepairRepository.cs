using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Application.Interfaces
{
    public interface IRepairRepository
    {
        void Add(Repair repair);
        Task<Repair?> GetByIdAsync(int id, CancellationToken ct);          // tracked للتعديل
        Task<Repair?> GetByIdReadOnlyAsync(int id, CancellationToken ct);  // AsNoTracking للقراءة
        Task<Device?> GetDeviceAsync(int deviceId, CancellationToken ct);
        Task<bool> IsUserInRoleAsync(int userId, string role, CancellationToken ct);
        Task<Repair?> GetByIdWithEstimatesAsync(int id, bool track, CancellationToken ct);
        Task<int?> GetCustomerUserIdAsync(int customerId, CancellationToken ct);

        Task<List<RepairStatusHistory>> GetHistoryAsync(int repairId, CancellationToken ct);
        Task<List<Diagnosis>> GetDiagnosesAsync(int repairId, CancellationToken ct);
    }
}
