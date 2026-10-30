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
            => _context.Repairs.Include(r => r.StatusHistory).FirstOrDefaultAsync(r => r.Id == id, ct);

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
    }
}
