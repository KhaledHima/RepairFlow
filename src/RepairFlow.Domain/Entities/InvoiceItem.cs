using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class InvoiceItem : BaseEntity
    {
        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; } = null!;

        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }  // Quantity * UnitPrice
    }
}
