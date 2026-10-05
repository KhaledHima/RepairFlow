using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class EstimateItem : BaseEntity
    {
        public int EstimateId { get; set; }
        public Estimate Estimate { get; set; } = null!;

        public int? PartId { get; set; } // null if it is a service or labor item, not a part
        public Part? Part { get; set; }

        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
    }
}
