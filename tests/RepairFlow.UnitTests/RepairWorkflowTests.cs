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

    [Fact]
    public void StartRepair_BeforeApproval_IsRejected()   // BR-04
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
        repair.SubmitForApproval(5, hasPendingEstimate: true);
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
    public void CompletedRepair_CannotGoBackToInRepair()    // AC-04
    {
        var repair = NewRepair();
        repair.AssignTechnician(5, 1);
        repair.StartDiagnosis(5);
        repair.SubmitForApproval(5, true);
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
        repair.SubmitForApproval(5, true);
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
        repair.SubmitForApproval(5, true);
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
}