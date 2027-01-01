using RepairFlow.Domain.Enums;

namespace RepairFlow.Application.DTOs.Repairs
{
    public class RepairDto
    {
        public int Id { get; set; }
        public string TrackingNumber { get; set; } = string.Empty;
        public int DeviceId { get; set; }
        public int CustomerId { get; set; }
        public int? AssignedTechnicianId { get; set; }
        public RepairStatus Status { get; set; }
        public string ReportedIssue { get; set; } = string.Empty;
        public DateTime IntakeAt { get; set; }
        public bool IsCancelled { get; set; }
        public decimal? CancellationFee { get; set; }
    }
}
