using RepairFlow.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RepairFlowDbContext _context;
        public UnitOfWork(RepairFlowDbContext context) => _context = context;

        public Task<int> SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);

        public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action, CancellationToken ct)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(ct);
            var result = await action();
            await tx.CommitAsync(ct);
            return result;
        }
    }
}
