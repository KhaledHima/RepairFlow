using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Enums
{
    public enum RepairStatus
    {
        Received = 0,
        Diagnosing = 1,
        WaitingForApproval = 2,
        Rejected = 3,
        Approved = 4,
        InRepair = 5,
        Testing = 6,
        ReadyForPickup = 7,
        Completed = 8,
        Cancelled = 9
    }
}
