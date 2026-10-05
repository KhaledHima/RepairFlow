using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    // Links a specific part consumption to a specific repair
    public class RepairPartUsage : BaseEntity
    {
        public int RepairId { get; set; }
        public Repair Repair { get; set; } = null!;

        public int PartId { get; set; }
        public Part Part { get; set; } = null!;

        public int Quantity { get; set; }
        public decimal UnitPriceAtUsage { get; set; } // snapshot of price at the time it was used
    }
}
