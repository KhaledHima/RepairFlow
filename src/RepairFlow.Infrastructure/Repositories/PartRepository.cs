using RepairFlow.Application.Interfaces;
using RepairFlow.Domain.Entities;
using RepairFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace RepairFlow.Infrastructure.Repositories
{
    public class PartRepository : IPartRepository
    {
        private readonly RepairFlowDbContext _context;
        public PartRepository(RepairFlowDbContext context) => _context = context;

        public Task<List<Part>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
            => _context.Parts.AsNoTracking().Where(p => ids.Contains(p.Id)).ToListAsync(ct);
    }
}
