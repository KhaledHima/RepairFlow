using RepairFlow.Application.DTOs.Customers;

namespace RepairFlow.Application.Interfaces;

public interface ICustomerService
{
    Task<CustomerDto> CreateAsync(CreateCustomerDto dto, CancellationToken ct);
    Task<CustomerDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<List<CustomerDto>> GetAllAsync(CancellationToken ct);
   Task LinkPortalAccountAsync(int customerId, CreatePortalAccountDto dto, CancellationToken ct);
}