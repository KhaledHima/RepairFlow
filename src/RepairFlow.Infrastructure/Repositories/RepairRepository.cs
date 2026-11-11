using RepairFlow.Application.Interfaces;
using RepairFlow.Domain.Entities;
using RepairFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace RepairFlow.Infrastructure.Repositories
{
    public class RepairRepository : IRepairRepository
    {
        private readonly RepairFlowDbContext _context;
        public RepairRepository(RepairFlowDbContext context) => _context = context;

        public void Add(Repair repair) => _context.Repairs.Add(repair);

        public Task<Repair?> GetByIdAsync(int id, CancellationToken ct)
                => _context.Repairs.FirstOrDefaultAsync(r => r.Id == id, ct);

        public Task<Repair?> GetByIdReadOnlyAsync(int id, CancellationToken ct)
             => _context.Repairs.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, ct);

        public Task<Device?> GetDeviceAsync(int deviceId, CancellationToken ct)
            => _context.Devices.AsNoTracking().FirstOrDefaultAsync(d => d.Id == deviceId, ct);

        public async Task<bool> IsUserInRoleAsync(int userId, string role, CancellationToken ct)
        {
            return await (from ur in _context.UserRoles
                          join r in _context.Roles on ur.RoleId equals r.Id
                          where ur.UserId == userId && r.Name == role
                          select ur).AnyAsync(ct);
        }
        public Task<Repair?> GetByIdWithEstimatesAsync(int id, bool track, CancellationToken ct)
        {
            IQueryable<Repair> query = _context.Repairs
                .Include(r => r.Estimates)
                .ThenInclude(e => e.Items);

            if (!track) query = query.AsNoTracking();
            return query.FirstOrDefaultAsync(r => r.Id == id, ct);
        }

        public Task<int?> GetCustomerUserIdAsync(int customerId, CancellationToken ct)
            => _context.Customers.AsNoTracking()
                .Where(c => c.Id == customerId)
                .Select(c => c.UserId)          
                .FirstOrDefaultAsync(ct);
    }
}
