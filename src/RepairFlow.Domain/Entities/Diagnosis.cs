using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class Diagnosis : BaseEntity
    {
        public int RepairId { get; set; }
        public Repair Repair { get; set; } = null!;

        public int TechnicianId { get; set; }
        public User Technician { get; set; } = null!;

        public string Findings { get; set; } = string.Empty;
        public string? Recommendations { get; set; }
    }
}
