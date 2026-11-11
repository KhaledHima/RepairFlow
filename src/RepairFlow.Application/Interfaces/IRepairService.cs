using RepairFlow.Application.DTOs.Repairs;


namespace RepairFlow.Application.Interfaces
{
    public interface IRepairService
    {
        Task<RepairDto> CreateAsync(CreateRepairDto dto, CancellationToken ct);
        Task<RepairDto> AssignTechnicianAsync(int repairId, AssignTechnicianDto dto, CancellationToken ct);
        Task<RepairDto?> GetByIdAsync(int id, CancellationToken ct);
        Task<RepairDto> StartDiagnosisAsync(int repairId, CancellationToken ct);
        Task<RepairDto> RequestNewEstimateAsync(int repairId, CancellationToken ct);
    
    }
}
