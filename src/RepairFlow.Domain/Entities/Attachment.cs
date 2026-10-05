using RepairFlow.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public  class Attachment : BaseEntity
    {
        public int RepairId { get; set; }
        public Repair Repair { get; set; } = null!;

        public string FileName { get; set; } = string.Empty;
        public string StoragePath { get; set; } = string.Empty;
        public string Context { get; set; } = string.Empty;  //  IntakeCondition, Diagnosis, Completion

        public int UploadedByUserId { get; set; }
        public User UploadedByUser { get; set; } = null!;
    }
}
