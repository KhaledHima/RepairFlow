using Microsoft.EntityFrameworkCore;
using RepairFlow.Application.Interfaces;
using RepairFlow.Domain.Entities;
using RepairFlow.Infrastructure.Persistence;

namespace RepairFlow.Infrastructure.Repositories;

public class DeviceRepository : IDeviceRepository
{
    private readonly RepairFlowDbContext _context;
    public DeviceRepository(RepairFlowDbContext context) => _context = context;

    public async Task AddAsync(Device device, CancellationToken ct)
        => await _context.Devices.AddAsync(device, ct);

    public Task<Device?> GetByIdAsync(int id, CancellationToken ct)
        => _context.Devices.AsNoTracking()
            .Include(d => d.DeviceType)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public Task<List<Device>> GetByCustomerIdAsync(int customerId, CancellationToken ct)
        => _context.Devices.AsNoTracking()
            .Include(d => d.DeviceType)
            .Where(d => d.CustomerId == customerId)
            .ToListAsync(ct);

    public Task<bool> CustomerExistsAsync(int customerId, CancellationToken ct)
        => _context.Customers.AnyAsync(c => c.Id == customerId, ct);

    public Task<bool> DeviceTypeExistsAsync(int deviceTypeId, CancellationToken ct)
        => _context.DeviceTypes.AnyAsync(t => t.Id == deviceTypeId, ct);

    public Task<bool> SerialNumberExistsAsync(string serialNumber, CancellationToken ct)
        => _context.Devices.AnyAsync(d => d.SerialNumber == serialNumber, ct);

    public Task SaveChangesAsync(CancellationToken ct)
        => _context.SaveChangesAsync(ct);
}