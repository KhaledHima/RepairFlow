using RepairFlow.Domain.Common;
using RepairFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class WarrantyClaim : BaseEntity
    {
        public int WarrantyId { get; set; }
        public Warranty Warranty { get; set; } = null!;
        

        public string Description { get; set; } = string.Empty;
        public WarrantyClaimStatus Status { get; set; } = WarrantyClaimStatus.Submitted;

        // If approved and new repair work is needed, link to the new Repair
        public int? NewRepairId { get; set; }
        public Repair? NewRepair { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedAt { get; set; }
    }
}
