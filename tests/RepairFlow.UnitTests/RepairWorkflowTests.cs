using RepairFlow.Domain.Entities;
using RepairFlow.Domain.Enums;
using RepairFlow.Domain.Exceptions;
using Xunit;

namespace RepairFlow.UnitTests;

public class RepairWorkflowTests
{
    private static Repair NewRepair()
    {
        var r = new Repair();
        r.SetTrackingNumber("RF-2026-000001");
        return r;
    }
    private static void SubmitEstimate(Repair repair, int technicianId = 5)
    => repair.SubmitEstimate( Estimate.Create(laborCost: 200m, items: [], requiresPartsWait: false, waitDays: null), technicianId);

    [Fact]
    public void StartRepair_BeforeApproval_IsRejected()   
    {
        var repair = NewRepair();
        repair.AssignTechnician(5, actorUserId: 1);
        repair.StartDiagnosis(1);

        Assert.Throws<DomainRuleException>(() => repair.StartRepair(5));
        Assert.Equal(RepairStatus.Diagnosing, repair.Status);
    }

    [Fact]
    public void StartDiagnosis_WithoutTechnician_IsRejected()
    {
        var repair = NewRepair();
        Assert.Throws<DomainRuleException>(() => repair.StartDiagnosis(1));
    }

    [Fact]
    public void HappyPath_ReachesCompleted_AndRecordsHistory()
    {
        var repair = NewRepair();
        repair.AssignTechnician(5, 1);
        repair.StartDiagnosis(5);
        SubmitEstimate(repair);
        repair.Approve(9);
        repair.StartRepair(5);
        repair.SendToTesting(5);
        repair.CompleteTesting(5, passed: true, notes: null);
        repair.HandOver(1);

        Assert.Equal(RepairStatus.Completed, repair.Status);
        Assert.NotNull(repair.CompletedAt);
        Assert.Equal(8, repair.StatusHistory.Count); // 1 assign + 7 transitions
    }

    [Fact]
    public void CompletedRepair_CannotGoBackToInRepair()  
    {
        var repair = NewRepair();
        repair.AssignTechnician(5, 1);
        repair.StartDiagnosis(5);
        SubmitEstimate(repair);
        repair.Approve(9);
        repair.StartRepair(5);
        repair.SendToTesting(5);
        repair.CompleteTesting(5, true, null);
        repair.HandOver(1);

        Assert.Throws<DomainRuleException>(() => repair.StartRepair(5));
    }

    [Fact]
    public void FailedTesting_ReturnsToInRepair()
    {
        var repair = NewRepair();
        repair.AssignTechnician(5, 1);
        repair.StartDiagnosis(5);
        SubmitEstimate(repair);
        repair.Approve(9);
        repair.StartRepair(5);
        repair.SendToTesting(5);
        repair.CompleteTesting(5, passed: false, notes: "Screen flicker");

        Assert.Equal(RepairStatus.InRepair, repair.Status);
    }

    [Fact]
    public void Cancel_AfterRepairStarted_ChargesFixedFee()
    {
        var repair = NewRepair();
        repair.AssignTechnician(5, 1);
        repair.StartDiagnosis(5);
        SubmitEstimate(repair);
        repair.Approve(9);
        repair.StartRepair(5);

        repair.Cancel(1, "Customer changed mind", fixedFee: 150m);

        Assert.Equal(150m, repair.CancellationFee);
        Assert.Equal(RepairStatus.Cancelled, repair.Status);
    }

    [Fact]
    public void Cancel_EarlyInDiagnosis_IsFree()
    {
        var repair = NewRepair();
        repair.Cancel(1, "No longer needed", fixedFee: 150m);
        Assert.Equal(0m, repair.CancellationFee);
    }

    [Fact]
    public void ApprovingTwice_IsRejected()   
    {
        var repair = NewRepair();
        repair.AssignTechnician(5, 1);
        repair.StartDiagnosis(5);
        SubmitEstimate(repair);
        repair.Approve(9);

        Assert.Throws<DomainRuleException>(() => repair.Approve(9));
    }

    [Fact]
    public void SubmitEstimate_BeforeDiagnosis_IsRejected()
    {
        var repair = NewRepair();
        Assert.Throws<DomainRuleException>(() => SubmitEstimate(repair));
    }

    [Fact]
    public void RejectedEstimate_IsKeptAsHistory_WhenNewEstimateIsCreated()   
    {
        var repair = NewRepair();
        repair.AssignTechnician(5, 1);
        repair.StartDiagnosis(5);
        SubmitEstimate(repair);
        repair.Reject(9, "Too expensive");
        repair.RequestNewEstimate(1);
        SubmitEstimate(repair);

        Assert.Equal(2, repair.Estimates.Count);
        Assert.Single(repair.Estimates, e => e.Status == EstimateStatus.Rejected);
        Assert.Equal(RepairStatus.WaitingForApproval, repair.Status);
    }

    [Fact]
    public void Estimate_RequiringPartsWait_NeedsWaitDays()
    {
        Assert.Throws<DomainRuleException>(() => Estimate.Create(100m, [], requiresPartsWait: true, waitDays: null));
    }

    [Fact]
    public void Estimate_Total_IsLaborPlusItems()  
    {
        var items = new[] { new EstimateItem { Description = "Screen", Quantity = 2, UnitPrice = 50m } }; Assert.Equal(130m, Estimate.Create(30m, items, false, null).TotalCost);
    }

    [Fact]
    public void CompleteTesting_BeforeTestingStage_IsRejected()
    {
        var repair = ApprovedRepair();
        Assert.Throws<DomainRuleException>(() => repair.CompleteTesting(5, passed: false, notes: "x"));
        Assert.Equal(RepairStatus.Approved, repair.Status);
    }

    [Fact]
    public void StartRepair_FromTesting_IsRejected()   
    {
        var repair = RepairInProgress();
        repair.SendToTesting(5);
        Assert.Throws<DomainRuleException>(() => repair.StartRepair(5));
        Assert.Equal(RepairStatus.Testing, repair.Status);
    }

    [Fact]
    public void StartDiagnosis_AfterRejection_IsRejected()   
    {
        var repair = RepairInDiagnosis();
        SubmitEstimate(repair);
        repair.Reject(9, "Too expensive");
        Assert.Throws<DomainRuleException>(() => repair.StartDiagnosis(5));
    }

    [Fact]
    public void HandOver_BeforeReadyForPickup_IsRejected()   
    {
        var repair = RepairInProgress();
        Assert.Throws<DomainRuleException>(() => repair.HandOver(1));
        Assert.Null(repair.CompletedAt);
    }

    [Fact]
    public void LogDelay_KeepsStatus_AndAddsHistoryEntry()   
    {
        var repair = RepairInProgress();
        var before = repair.StatusHistory.Count;

        repair.LogDelay(5, "Screen shipment delayed 3 days");

        Assert.Equal(RepairStatus.InRepair, repair.Status);
        Assert.Equal(before + 1, repair.StatusHistory.Count);
    }

    [Fact]
    public void LogDelay_OutsideInRepair_IsRejected()
    {
        Assert.Throws<DomainRuleException>(() => NewRepair().LogDelay(5, "x"));
    }

    [Fact]
    public void CompletedRepair_CannotBeCancelled()   
    {
        var repair = CompletedRepair();
        Assert.Throws<DomainRuleException>(() => repair.Cancel(1, "changed my mind", 150m));
        Assert.Equal(RepairStatus.Completed, repair.Status);
    }

    [Fact]
    public void AddDiagnosis_OnClosedRepair_IsRejected()
    {
        var repair = CompletedRepair();
        Assert.Throws<DomainRuleException>(() => repair.AddDiagnosis(5, "late note", null));
    }

    private static Repair RepairInDiagnosis()
    {
        var r = NewRepair();
        r.AssignTechnician(5, 1);
        r.StartDiagnosis(5);
        return r;
    }

    private static Repair ApprovedRepair()
    {
        var r = RepairInDiagnosis();
        SubmitEstimate(r);
        r.Approve(9);
        return r;
    }

    private static Repair RepairInProgress()
    {
        var r = ApprovedRepair();
        r.StartRepair(5);
        return r;
    }

    private static Repair CompletedRepair()
    {
        var r = RepairInProgress();
        r.SendToTesting(5);
        r.CompleteTesting(5, passed: true, notes: null);
        r.HandOver(1);
        return r;
    }
}