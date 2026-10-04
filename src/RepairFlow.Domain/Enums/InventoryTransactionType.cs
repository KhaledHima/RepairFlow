using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Enums
{
    public enum InventoryTransactionType
    {
        Purchase = 0,
        Consumption = 1,
        Return = 2,
        Adjustment = 3,
        Damage = 4
    }
}
