using RepairFlow.Domain.Common;
using RepairFlow.Domain.Enums;
using RepairFlow.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class Repair : BaseEntity
    {
        public string TrackingNumber { get; private set; } = string.Empty; // RF-2026-000123

        public int DeviceId { get; set; }
        public Device Device { get; set; } = null!;

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int? AssignedTechnicianId { get; private set; }
        public User? AssignedTechnician { get; set; }

        public RepairStatus Status { get; private set; } = RepairStatus.Received;

        public string ReportedIssue { get; set; } = string.Empty;
        public string? InitialConditionNotes { get; set; }

        public DateTime IntakeAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; private set; }

        // Cancellation details (free before InRepair, fixed fee after)
        public bool IsCancelled { get; private set; }
        public decimal? CancellationFee { get; private set; }
        public string? CancellationReason { get; private set; }

        public ICollection<RepairStatusHistory> StatusHistory { get; set; } = new List<RepairStatusHistory>();
        public ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();
        public ICollection<Estimate> Estimates { get; set; } = new List<Estimate>();
        public ICollection<RepairPartUsage> PartsUsed { get; set; } = new List<RepairPartUsage>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

        public Invoice? Invoice { get; set; }
        public Warranty? Warranty { get; set; }




        // ---------- Lifecycle ----------

        private static readonly Dictionary<RepairStatus, RepairStatus[]> AllowedTransitions = new()
        {
            [RepairStatus.Received] = [RepairStatus.Diagnosing, RepairStatus.Cancelled],
            [RepairStatus.Diagnosing] = [RepairStatus.WaitingForApproval, RepairStatus.Cancelled],
            [RepairStatus.WaitingForApproval] = [RepairStatus.Approved, RepairStatus.Rejected],
            [RepairStatus.Rejected] = [RepairStatus.Diagnosing, RepairStatus.Cancelled],
            [RepairStatus.Approved] = [RepairStatus.InRepair, RepairStatus.Cancelled],
            [RepairStatus.InRepair] = [RepairStatus.Testing, RepairStatus.Cancelled],
            [RepairStatus.Testing] = [RepairStatus.ReadyForPickup, RepairStatus.InRepair, RepairStatus.Cancelled],
            [RepairStatus.ReadyForPickup] = [RepairStatus.Completed],
            [RepairStatus.Completed] = [],
            [RepairStatus.Cancelled] = []
        };

        public bool CanTransitionTo(RepairStatus target)
            => AllowedTransitions[Status].Contains(target);

        private void TransitionTo(RepairStatus target, int actorUserId, string? note = null)
        {
            if (!CanTransitionTo(target))
                throw new DomainRuleException($"Cannot move a repair from {Status} to {target}.");

            StatusHistory.Add(new RepairStatusHistory
            {
                FromStatus = Status,
                ToStatus = target,
                ActorUserId = actorUserId,
                Note = note
            });

            Status = target;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AssignTechnician(int technicianId, int actorUserId)
        {
            if (Status is RepairStatus.Completed or RepairStatus.Cancelled)
                throw new DomainRuleException("Cannot assign a technician to a closed repair.");

            AssignedTechnicianId = technicianId;
            StatusHistory.Add(new RepairStatusHistory
            {
                FromStatus = Status,
                ToStatus = Status,
                ActorUserId = actorUserId,
                Note = $"Technician assigned: {technicianId}"
            });
            UpdatedAt = DateTime.UtcNow;
        }

        public void StartDiagnosis(int actorUserId)
        {
            if (AssignedTechnicianId is null)
                throw new DomainRuleException("A technician must be assigned before diagnosis starts.");
            TransitionTo(RepairStatus.Diagnosing, actorUserId);
        }

        public void SubmitForApproval(int actorUserId, bool hasPendingEstimate)
        {
            if (!hasPendingEstimate)
                throw new DomainRuleException("A pending estimate is required before requesting approval.");
            TransitionTo(RepairStatus.WaitingForApproval, actorUserId);
        }

        public void Approve(int actorUserId) => TransitionTo(RepairStatus.Approved, actorUserId);
        public void Reject(int actorUserId, string? reason) => TransitionTo(RepairStatus.Rejected, actorUserId, reason);

        public void StartRepair(int actorUserId) => TransitionTo(RepairStatus.InRepair, actorUserId);   // الوحيد المسموح له يدخل InRepair هو من Approved
        public void SendToTesting(int actorUserId) => TransitionTo(RepairStatus.Testing, actorUserId);

        public void CompleteTesting(int actorUserId, bool passed, string? notes)
        {
            TransitionTo(passed ? RepairStatus.ReadyForPickup : RepairStatus.InRepair, actorUserId, notes ?? (passed ? "Testing passed" : "Testing failed"));
        }

        public void HandOver(int actorUserId)
        {
            TransitionTo(RepairStatus.Completed, actorUserId);
            CompletedAt = DateTime.UtcNow;
        }

        public void LogDelay(int actorUserId, string note)
        {
            if (Status != RepairStatus.InRepair)
            {
                throw new DomainRuleException("Delays can only be logged while the repair is in progress.");
            }
            StatusHistory.Add(new RepairStatusHistory
            {
                FromStatus = Status,
                ToStatus = Status,
                ActorUserId = actorUserId,
                Note = $"Delay: {note}"
            });
        }

        public void Cancel(int actorUserId, string reason, decimal fixedFee)
        {
            var fee = Status is RepairStatus.Received or RepairStatus.Diagnosing or RepairStatus.Rejected or RepairStatus.WaitingForApproval ? 0m : fixedFee;

            TransitionTo(RepairStatus.Cancelled, actorUserId, reason);
            IsCancelled = true;
            CancellationReason = reason;
            CancellationFee = fee;
        }

        public void RecordIntake(int actorUserId)
        {
            StatusHistory.Add(new RepairStatusHistory
            {
                FromStatus = null,
                ToStatus = RepairStatus.Received,
                ActorUserId = actorUserId,
                Note = "Device received"
            });
        }

        public void SetTrackingNumber(string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
                throw new DomainRuleException("Tracking number is required.");
            TrackingNumber = trackingNumber;
        }
    }


}
