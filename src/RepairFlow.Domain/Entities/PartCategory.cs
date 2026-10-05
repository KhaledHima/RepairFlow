using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class PartCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty; // Screens, Batteries
    }
}
