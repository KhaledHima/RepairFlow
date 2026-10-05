using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class Part : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Sku { get; set; }

        public int PartCategoryId { get; set; }
        public PartCategory PartCategory { get; set; } = null!;

        public decimal UnitCost { get; set; }  //what pay to the supplier
        public decimal UnitPrice { get; set; } // what charge the customer  

        public int QuantityInStock { get; set; } // how many in stock
        public int LowStockThreshold { get; set; } = 5; // when to alert for low stock

        public ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();

    }
}
