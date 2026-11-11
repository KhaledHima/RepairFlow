using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Application.Interfaces
{
    public interface IPartRepository
    {
        Task<List<Part>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
    }
}
