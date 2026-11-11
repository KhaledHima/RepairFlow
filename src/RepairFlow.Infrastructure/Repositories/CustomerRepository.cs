using Microsoft.EntityFrameworkCore;
using RepairFlow.Application.Interfaces;
using RepairFlow.Domain.Entities;
using RepairFlow.Infrastructure.Persistence;

namespace RepairFlow.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly RepairFlowDbContext _context;

    public CustomerRepository(RepairFlowDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Customer customer, CancellationToken ct)
    {
        await _context.Customers.AddAsync(customer, ct);
    }

    public async Task<Customer?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<List<Customer>> GetAllAsync(CancellationToken ct)
    {
        return await _context.Customers
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await _context.SaveChangesAsync(ct);
    }
    public Task<Customer?> GetTrackedByIdAsync(int id, CancellationToken ct)
    => _context.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);
}