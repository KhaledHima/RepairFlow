using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class AuditLog : BaseEntity
    {
        public int ActorUserId { get; set; }
        public User ActorUser { get; set; } = null!;

        public string Action { get; set; } = string.Empty; // InventoryAdjustment, RoleChanged
        public string EntityType { get; set; } = string.Empty; // Part , User
        public int EntityId { get; set; } 
        public string? Details { get; set; } 
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow; 
    }
}
