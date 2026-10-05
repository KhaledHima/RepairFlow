using RepairFlow.Domain.Common;
using RepairFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class Repair : BaseEntity
    {
        public string TrackingNumber { get; set; } = string.Empty; // RF-2026-000123

        public int DeviceId { get; set; }
        public Device Device { get; set; } = null!;

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int? AssignedTechnicianId { get; set; }
        public User? AssignedTechnician { get; set; }

        public RepairStatus Status { get; set; } = RepairStatus.Received;

        public string ReportedIssue { get; set; } = string.Empty;
        public string? InitialConditionNotes { get; set; }

        public DateTime IntakeAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        // Cancellation details (free before InRepair, fixed fee after)
        public bool IsCancelled { get; set; }
        public decimal? CancellationFee { get; set; }
        public string? CancellationReason { get; set; }

        public ICollection<RepairStatusHistory> StatusHistory { get; set; } = new List<RepairStatusHistory>();
        public ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();
        public ICollection<Estimate> Estimates { get; set; } = new List<Estimate>();
        public ICollection<RepairPartUsage> PartsUsed { get; set; } = new List<RepairPartUsage>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

        public Invoice? Invoice { get; set; }
        public Warranty? Warranty { get; set; }
    }
}
