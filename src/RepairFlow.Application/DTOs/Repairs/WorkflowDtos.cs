using System.ComponentModel.DataAnnotations;
using RepairFlow.Domain.Enums;

namespace RepairFlow.Application.DTOs.Repairs;

public class CompleteTestingDto
{
    [Required] public bool? Passed { get; set; }
    [MaxLength(1000)] public string? Notes { get; set; }
}

public class CancelRepairDto
{
    [Required, MaxLength(500)] public string Reason { get; set; } = string.Empty;
}

public class LogDelayDto
{
    [Required, MaxLength(500)] public string Note { get; set; } = string.Empty;
}

public class CreateDiagnosisDto
{
    [Required, MaxLength(2000)] public string Findings { get; set; } = string.Empty;
    [MaxLength(1000)] public string? RecommendedAction { get; set; }
}

public class DiagnosisDto
{
    public int Id { get; set; }
    public int RepairId { get; set; }
    public int TechnicianId { get; set; }
    public string Findings { get; set; } = string.Empty;
    public string? RecommendedAction { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RepairHistoryEntryDto
{
    public RepairStatus? FromStatus { get; set; }
    public RepairStatus ToStatus { get; set; }
    public int? ActorUserId { get; set; }   // hidden from customers
    public string? Note { get; set; }       // hidden from customers
    public DateTime OccurredAt { get; set; }
}