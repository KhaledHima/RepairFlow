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

        Task<RepairDto> StartRepairAsync(int repairId, CancellationToken ct);
        Task<RepairDto> SendToTestingAsync(int repairId, CancellationToken ct);
        Task<RepairDto> CompleteTestingAsync(int repairId, CompleteTestingDto dto, CancellationToken ct);
        Task<RepairDto> HandOverAsync(int repairId, CancellationToken ct);
        Task<RepairDto> CancelAsync(int repairId, CancelRepairDto dto, CancellationToken ct);
        Task<RepairDto> LogDelayAsync(int repairId, LogDelayDto dto, CancellationToken ct);
        Task<DiagnosisDto> AddDiagnosisAsync(int repairId, CreateDiagnosisDto dto, CancellationToken ct);
        Task<List<DiagnosisDto>> GetDiagnosesAsync(int repairId, CancellationToken ct);
        Task<List<RepairHistoryEntryDto>> GetHistoryAsync(int repairId, CancellationToken ct);
    }
}
