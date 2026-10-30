using System.ComponentModel.DataAnnotations;

namespace RepairFlow.Application.DTOs.Repairs
{
    public class AssignTechnicianDto
    {
        [Required] public int TechnicianId { get; set; }
    }
}
