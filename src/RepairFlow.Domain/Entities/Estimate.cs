using RepairFlow.Domain.Common;
using RepairFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    //An immutable record of a price quote shown to the customer.
    // Once Approved/Rejected/Expired . Closed, it cannot be modified.
      // a new Estimate is created instead if a revised quote is needed.
    public class Estimate : BaseEntity
    {
        public int RepairId { get; set; }
        public Repair Repair { get; set; } = null!;

        public EstimateStatus Status { get; set; } = EstimateStatus.Pending;

        public decimal LaborCost { get; set; }
        public decimal TotalCost { get; set; } // Total cost including parts(EstimateItems) and labor
   
        public bool RequiresPartsWait { get; set; } 
        public int? EstimatedWaitDays { get; set; } // Estimated wait time for parts if RequiresPartsWait is true
    
        public DateTime DecidedAt { get; set; }
        public int? DecidedByUserId { get; set; } // staff who recorded the decision (may be the customer's own portal action)
    
        public ICollection<EstimateItem> Items { get; set; } = new List<EstimateItem>();
    }
}
