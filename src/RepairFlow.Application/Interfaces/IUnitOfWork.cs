using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Application.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct);
        Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action, CancellationToken ct);
    }
}
