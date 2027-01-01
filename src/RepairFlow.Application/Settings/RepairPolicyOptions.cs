namespace RepairFlow.Application.Settings;

public class RepairPolicyOptions
{
    public const string SectionName = "RepairPolicy";
    public decimal CancellationFee { get; set; } = 150m;
}