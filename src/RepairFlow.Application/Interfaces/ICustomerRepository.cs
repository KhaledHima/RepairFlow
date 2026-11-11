using RepairFlow.Domain.Entities;

namespace RepairFlow.Application.Interfaces;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer, CancellationToken ct);
    Task<Customer?> GetByIdAsync(int id, CancellationToken ct);
    Task<List<Customer>> GetAllAsync(CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
   Task<Customer?> GetTrackedByIdAsync(int id, CancellationToken ct);
}