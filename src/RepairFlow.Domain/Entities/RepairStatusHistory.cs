using RepairFlow.Domain.Common;
using RepairFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

// Audit trail of every status transition a repair goes through.
// Also used for delay notes 
namespace RepairFlow.Domain.Entities
{
    public class RepairStatusHistory : BaseEntity
    {
        public int RepairId { get; set; }
        public Repair Repair { get; set; } = null!;

        public RepairStatus? FromStatus { get; set; }
        public RepairStatus ToStatus { get; set; }

        public int ActorUserId { get; set; }
        public User ActorUser { get; set; } = null!;

        public string? Note { get; set; } // Delay: part arriving late, +3 days
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}
