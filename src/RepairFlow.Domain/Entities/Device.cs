using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class Device : BaseEntity
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int DeviceTypeId { get; set; }
        public DeviceType DeviceType { get; set; } = null!;

        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }

        public ICollection<Repair> Repairs { get; set; } = new List<Repair>();
    }
}
