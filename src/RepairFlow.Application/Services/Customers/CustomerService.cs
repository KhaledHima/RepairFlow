using RepairFlow.Application.DTOs.Customers;
using RepairFlow.Application.Interfaces;
using RepairFlow.Domain.Entities;

namespace RepairFlow.Application.Services.Customers;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto, CancellationToken ct)
    {
        var customer = new Customer
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email
        };

        await _customerRepository.AddAsync(customer, ct);
        await _customerRepository.SaveChangesAsync(ct);

        return MapToDto(customer);
    }

    public async Task<CustomerDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var customer = await _customerRepository.GetByIdAsync(id, ct);
        return customer is null ? null : MapToDto(customer);
    }

    public async Task<List<CustomerDto>> GetAllAsync(CancellationToken ct)
    {
        var customers = await _customerRepository.GetAllAsync(ct);
        return customers.Select(MapToDto).ToList();
    }

    private static CustomerDto MapToDto(Customer c) => new()
    {
        Id = c.Id,
        FullName = c.FullName,
        PhoneNumber = c.PhoneNumber,
        Email = c.Email,
        CreatedAt = c.CreatedAt
    };
}