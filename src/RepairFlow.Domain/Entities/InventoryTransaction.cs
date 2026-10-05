using RepairFlow.Domain.Common;
using RepairFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    // Every stock movement must be traceable through a transaction

    public class InventoryTransaction : BaseEntity
    {
        public int PartId { get; set; }
        public Part Part { get; set; } = null!;

        public InventoryTransactionType Type { get; set; }
        public int Quantity { get; set; }  // positive for Purchase/Return, negative for Consumption/Damage
   
        public int? RelatedRepairId { get; set; } // set when Type = Consumption    
        public Repair? RelatedRepair { get; set; } 

        public int PerformedByUserId { get; set; }
        public User PerformedByUser { get; set; } = null!;

        public string? Notes { get; set; } 
    }
}
