using RepairFlow.Domain.Common;
using RepairFlow.Domain.Enums;
using RepairFlow.Domain.Exceptions;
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
        private Estimate() { } 

        public int RepairId { get; set; }
        public Repair Repair { get; set; } = null!;

        public EstimateStatus Status { get; set; } = EstimateStatus.Pending;

        public decimal LaborCost { get; set; }
        public decimal TotalCost { get; set; } // Total cost including parts(EstimateItems) and labor
   
        public bool RequiresPartsWait { get; set; } 
        public int? EstimatedWaitDays { get; set; } // Estimated wait time for parts if RequiresPartsWait is true
    
        public DateTime? DecidedAt { get; set; }
        public int? DecidedByUserId { get; set; } // staff who recorded the decision (may be the customer's own portal action)
        public string? DecisionNote { get; set; }  
        public ICollection<EstimateItem> Items { get; set; } = new List<EstimateItem>();


        public static Estimate Create(decimal laborCost, IEnumerable<EstimateItem> items, bool requiresPartsWait, int? waitDays)
        {
            var list = items.ToList();

            if (laborCost < 0)
                throw new DomainRuleException("Labor cost cannot be negative.");
            if (list.Any(i => i.Quantity <= 0 || i.UnitPrice < 0))
                throw new DomainRuleException("Estimate items must have a positive quantity and a non-negative price.");
            if (laborCost == 0 && list.Count == 0)
                throw new DomainRuleException("An estimate must contain labor cost or at least one part.");
            if (requiresPartsWait && waitDays is null or <= 0)
                throw new DomainRuleException("Estimated wait days are required when parts are not in stock.");

            return new Estimate
            {
                LaborCost = laborCost,
                Items = list,
                RequiresPartsWait = requiresPartsWait,
                EstimatedWaitDays = requiresPartsWait ? waitDays : null,
                TotalCost = laborCost + list.Sum(i => i.Quantity * i.UnitPrice) // deterministic
            };
        
        }

        internal void Approve(int actorUserId) => Decide(EstimateStatus.Approved, actorUserId, null);
        internal void Reject(int actorUserId, string reason) => Decide(EstimateStatus.Rejected, actorUserId, reason);

        private void Decide(EstimateStatus decision, int actorUserId, string? note)
        {
            if (Status != EstimateStatus.Pending) 
                throw new DomainRuleException($"This estimate is already {Status} and cannot be changed.");

            Status = decision;
            DecidedAt = DateTime.UtcNow;
            DecidedByUserId = actorUserId;
            DecisionNote = note;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
