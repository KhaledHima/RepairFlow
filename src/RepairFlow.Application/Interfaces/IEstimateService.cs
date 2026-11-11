using RepairFlow.Application.DTOs.Estimates;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Application.Interfaces
{
    public interface IEstimateService
    {
        Task<EstimateDto> CreateAsync(int repairId, CreateEstimateDto dto, CancellationToken ct);
        Task<List<EstimateDto>> GetByRepairAsync(int repairId, CancellationToken ct);
        Task<EstimateDto> ApproveAsync(int repairId, CancellationToken ct);
        Task<EstimateDto> RejectAsync(int repairId, RejectEstimateDto dto, CancellationToken ct);
    }

}
