using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class Invoice : BaseEntity
    {
        public int RepairdId { get; set; }
        public Repair Repair { get; set; } = null!;

        public string InvoiceNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime IssueAt { get; set; } = DateTime.UtcNow;

        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
}
