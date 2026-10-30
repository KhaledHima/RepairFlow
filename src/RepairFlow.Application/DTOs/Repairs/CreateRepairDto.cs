using System.ComponentModel.DataAnnotations;

namespace RepairFlow.Application.DTOs.Repairs
{
    public class CreateRepairDto
    {
        [Required] 
        public int DeviceId { get; set; }

        [Required, MaxLength(1000)] 
        public string ReportedIssue { get; set; } = string.Empty;

        [MaxLength(1000)] 
        public string? InitialConditionNotes { get; set; }
    }
}
