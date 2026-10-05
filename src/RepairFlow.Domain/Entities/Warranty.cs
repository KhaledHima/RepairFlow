using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class Warranty : BaseEntity
    {
        public int RepairId { get; set; }
        public Repair Repair { get; set; } = null!;

        public int CoverageDays { get; set; }  // 90
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }  //computed: StartDate + CoverageDays

        public ICollection<WarrantyClaim> Claims { get; set; } = new List<WarrantyClaim>();
    }
}
