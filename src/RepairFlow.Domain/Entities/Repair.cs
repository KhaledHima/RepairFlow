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
            if (Status != RepairStatus.Received)
                throw new DomainRuleException("Diagnosis can only be started on a newly received repair.");
            if (AssignedTechnicianId is null)
                throw new DomainRuleException("A technician must be assigned before diagnosis starts.");
            TransitionTo(RepairStatus.Diagnosing, actorUserId);
        }

        public Estimate? PendingEstimate => Estimates.FirstOrDefault(e => e.Status == EstimateStatus.Pending);

        public void SubmitEstimate(Estimate estimate, int actorUserId)
        {
            if (Status != RepairStatus.Diagnosing)
                throw new DomainRuleException("An estimate can only be prepared while the repair is being diagnosed.");

            TransitionTo(RepairStatus.WaitingForApproval, actorUserId, $"Estimate submitted (total {estimate.TotalCost:0.00})");
            Estimates.Add(estimate);
        }

        public Estimate Approve(int actorUserId)
        {
            var estimate = PendingEstimate ?? throw new DomainRuleException("There is no pending estimate to approve.");
            TransitionTo(RepairStatus.Approved, actorUserId, "Estimate approved");
            estimate.Approve(actorUserId);
            return estimate;
        }

        public Estimate Reject(int actorUserId, string reason)
        {
            var estimate = PendingEstimate ?? throw new DomainRuleException("There is no pending estimate to reject.");
            TransitionTo(RepairStatus.Rejected, actorUserId, $"Estimate rejected: {reason}");
            estimate.Reject(actorUserId, reason);
            return estimate;
        }

        public void RequestNewEstimate(int actorUserId)
        {
            if (Status != RepairStatus.Rejected)
                throw new DomainRuleException("A new estimate can only be requested after the previous one was rejected.");
            TransitionTo(RepairStatus.Diagnosing, actorUserId, "New estimate requested");
        }

        public void StartRepair(int actorUserId)
        {
            if (Status != RepairStatus.Approved)
                throw new DomainRuleException("Repair work can only start after the estimate was approved.");
            TransitionTo(RepairStatus.InRepair, actorUserId);
        }
        public void SendToTesting(int actorUserId) => TransitionTo(RepairStatus.Testing, actorUserId);

        public void CompleteTesting(int actorUserId, bool passed, string? notes)
        {
            if (Status != RepairStatus.Testing)
                throw new DomainRuleException("Testing can only be completed while the repair is in the Testing stage.");

            TransitionTo(passed ? RepairStatus.ReadyForPickup : RepairStatus.InRepair,
                         actorUserId, notes ?? (passed ? "Testing passed" : "Testing failed"));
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
            var fee = CancellationIsChargeable ? fixedFee : 0m;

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

        public bool CancellationIsChargeable
    => Status is RepairStatus.Approved or RepairStatus.InRepair or RepairStatus.Testing;

        public Diagnosis AddDiagnosis(int authorUserId, string findings, string? recommendedAction)
        {
            if (Status is not (RepairStatus.Diagnosing or RepairStatus.InRepair or RepairStatus.Testing))
                throw new DomainRuleException(
                    "Diagnosis notes can only be added while the repair is being diagnosed, repaired or tested.");
            if (string.IsNullOrWhiteSpace(findings))
                throw new DomainRuleException("Findings are required.");

            var diagnosis = new Diagnosis
            {
                TechnicianId = authorUserId, 
                Findings = findings.Trim(),
                Recommendations = recommendedAction?.Trim()
            };
            Diagnoses.Add(diagnosis);
            UpdatedAt = DateTime.UtcNow;
            return diagnosis;
        }
    }


}
