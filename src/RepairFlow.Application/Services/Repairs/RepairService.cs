using RepairFlow.Application.DTOs.Repairs;
using RepairFlow.Application.Exceptions;
using RepairFlow.Application.Interfaces;
using RepairFlow.Domain.Entities;


namespace RepairFlow.Application.Services.Repairs
{
    public class RepairService : IRepairService
    {
        private readonly IRepairRepository _repairs;
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUser _user;
        private readonly RepairAccessPolicy _access;

        public RepairService(IRepairRepository repairs, IUnitOfWork uow, ICurrentUser user, RepairAccessPolicy access)
        {
            _repairs = repairs;
            _uow = uow;
            _user = user;
            _access = access;
        }

        public async Task<RepairDto> CreateAsync(CreateRepairDto dto, CancellationToken ct)
        {
            var device = await _repairs.GetDeviceAsync(dto.DeviceId, ct)
                ?? throw new NotFoundException($"Device {dto.DeviceId} was not found.");

            var repair = new Repair
            {
                DeviceId = device.Id,
                CustomerId = device.CustomerId,
                ReportedIssue = dto.ReportedIssue,
                InitialConditionNotes = dto.InitialConditionNotes
            };
            repair.RecordIntake(_user.UserId);

            await _uow.ExecuteInTransactionAsync(async () =>
            {
                _repairs.Add(repair);
                await _uow.SaveChangesAsync(ct);                       

                repair.SetTrackingNumber($"RF-{DateTime.UtcNow.Year}-{repair.Id:D6}");
                await _uow.SaveChangesAsync(ct);
                return repair.Id;
            }, ct);

            return Map(repair);
        }

        public async Task<RepairDto> AssignTechnicianAsync(int repairId, AssignTechnicianDto dto, CancellationToken ct)
        {
            var repair = await _repairs.GetByIdAsync(repairId, ct) ?? throw new NotFoundException($"Repair {repairId} was not found.");

            if (!await _repairs.IsUserInRoleAsync(dto.TechnicianId, "Technician", ct))
                throw new BusinessRuleException("The selected user is not a technician.");

            repair.AssignTechnician(dto.TechnicianId, _user.UserId);
            await _uow.SaveChangesAsync(ct);
            return Map(repair);
        }

        public async Task<RepairDto?> GetByIdAsync(int id, CancellationToken ct)
        {
            var repair = await _repairs.GetByIdReadOnlyAsync(id, ct);
            if (repair is null || !await _access.CanViewAsync(repair, ct)) return null; // → 404
            return Map(repair);
        }

        public async Task<RepairDto> StartDiagnosisAsync(int repairId, CancellationToken ct)
        {
            var repair = await _repairs.GetByIdAsync(repairId, ct) ?? throw new NotFoundException($"Repair {repairId} was not found.");

            if (!_access.CanWorkAsTechnician(repair))
                throw new ForbiddenException("Only the assigned technician or a manager can start the diagnosis.");

            repair.StartDiagnosis(_user.UserId);
            await _uow.SaveChangesAsync(ct);
            return Map(repair);
        }

        public async Task<RepairDto> RequestNewEstimateAsync(int repairId, CancellationToken ct)
        {
            var repair = await _repairs.GetByIdAsync(repairId, ct);
            if (repair is null || !await _access.CanActForCustomerAsync(repair, ct))
                throw new NotFoundException($"Repair {repairId} was not found.");

            repair.RequestNewEstimate(_user.UserId);
            await _uow.SaveChangesAsync(ct);
            return Map(repair);
        }

        private static RepairDto Map(Repair r) => new()
        {
            Id = r.Id,
            TrackingNumber = r.TrackingNumber,
            DeviceId = r.DeviceId,
            CustomerId = r.CustomerId,
            AssignedTechnicianId = r.AssignedTechnicianId,
            Status = r.Status,
            ReportedIssue = r.ReportedIssue,
            IntakeAt = r.IntakeAt,
            IsCancelled = r.IsCancelled,
            CancellationFee = r.CancellationFee
        };
    }
}
