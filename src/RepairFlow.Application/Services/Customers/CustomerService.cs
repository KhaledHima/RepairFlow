using RepairFlow.Application.DTOs.Customers;
using RepairFlow.Application.Exceptions;
using RepairFlow.Application.Interfaces;
using RepairFlow.Domain.Entities;

namespace RepairFlow.Application.Services.Customers;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IAuthService _auth;
    private readonly IUnitOfWork _uow;

    public CustomerService(ICustomerRepository customerRepository , IAuthService auth, IUnitOfWork uow)
    {
        _customerRepository = customerRepository;
        _auth = auth;
        _uow = uow;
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
    public async Task LinkPortalAccountAsync(int customerId, CreatePortalAccountDto dto, CancellationToken ct)
    {
        var customer = await _customerRepository.GetTrackedByIdAsync(customerId, ct)
            ?? throw new NotFoundException($"Customer {customerId} was not found.");

 
        await _uow.ExecuteInTransactionAsync(async () =>
        {
            var (ok, userId, errors) = await _auth.RegisterCustomerUserAsync(
                customer.FullName, dto.Email, dto.Password);
            if (!ok) throw new BusinessRuleException(string.Join(" ", errors));

            customer.LinkUser(userId!.Value);
            await _uow.SaveChangesAsync(ct);
            return true;
        }, ct);
    }
}