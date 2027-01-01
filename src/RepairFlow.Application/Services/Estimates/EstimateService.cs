using RepairFlow.Application.DTOs.Estimates;
using RepairFlow.Application.Exceptions;
using RepairFlow.Application.Interfaces;
using RepairFlow.Application.Services.Repairs;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Application.Services.Estimates
{
    public class EstimateService : IEstimateService
    {
        private readonly IRepairRepository _repairs;
        private readonly IPartRepository _parts;
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUser _user;
        private readonly RepairAccessPolicy _access;

        public EstimateService(IRepairRepository repairs, IPartRepository parts, IUnitOfWork uow,
            ICurrentUser user, RepairAccessPolicy access)
        {
            _repairs = repairs; _parts = parts; _uow = uow; _user = user; _access = access;
        }

        public async Task<EstimateDto> CreateAsync(int repairId, CreateEstimateDto dto, CancellationToken ct)
        {
            var repair = await _repairs.GetByIdWithEstimatesAsync(repairId, track: true, ct)
                ?? throw new NotFoundException($"Repair {repairId} was not found.");

            if (!_access.CanWorkAsTechnician(repair))
                throw new ForbiddenException("Only the assigned technician or a manager can prepare an estimate.");

            var lines = dto.Items.GroupBy(i => i.PartId)
                .Select(g => (PartId: g.Key, Quantity: g.Sum(x => x.Quantity))).ToList();

            var parts = await _parts.GetByIdsAsync(lines.Select(l => l.PartId).ToList(), ct);

            var missing = lines.Select(l => l.PartId).Except(parts.Select(p => p.Id)).ToList();
            if (missing.Count > 0)
                throw new NotFoundException($"Part(s) not found: {string.Join(", ", missing)}.");

            var items = new List<EstimateItem>();
            var requiresWait = false;
            foreach (var (partId, quantity) in lines)
            {
                var part = parts.Single(p => p.Id == partId);
                requiresWait |= part.QuantityInStock < quantity;

                items.Add(new EstimateItem
                {
                    PartId = part.Id,
                    Description = part.Name,
                    Quantity = quantity,
                    UnitPrice = part.UnitPrice
                });
            }

            var estimate = Estimate.Create(dto.LaborCost, items, requiresWait, dto.EstimatedWaitDays);
            repair.SubmitEstimate(estimate, _user.UserId);

            await _uow.SaveChangesAsync(ct);
            return Map(repair, estimate);
        }

        public async Task<List<EstimateDto>> GetByRepairAsync(int repairId, CancellationToken ct)
        {
            var repair = await _repairs.GetByIdWithEstimatesAsync(repairId, track: false, ct);
            if (repair is null || !await _access.CanViewAsync(repair, ct))
                throw new NotFoundException($"Repair {repairId} was not found.");

            return repair.Estimates.OrderByDescending(e => e.CreatedAt).Select(e => Map(repair, e)).ToList();
        }

        public async Task<EstimateDto> ApproveAsync(int repairId, CancellationToken ct)
        {
            var repair = await LoadForDecisionAsync(repairId, ct);
            var estimate = repair.Approve(_user.UserId);
            await _uow.SaveChangesAsync(ct);
            return Map(repair, estimate);
        }

        public async Task<EstimateDto> RejectAsync(int repairId, RejectEstimateDto dto, CancellationToken ct)
        {
            var repair = await LoadForDecisionAsync(repairId, ct);
            var estimate = repair.Reject(_user.UserId, dto.Reason);
            await _uow.SaveChangesAsync(ct);
            return Map(repair, estimate);
        }

        private async Task<Repair> LoadForDecisionAsync(int repairId, CancellationToken ct)
        {
            var repair = await _repairs.GetByIdWithEstimatesAsync(repairId, track: true, ct);

            if (repair is null || !await _access.CanActForCustomerAsync(repair, ct))
                throw new NotFoundException($"Repair {repairId} was not found.");
            return repair;
        }

        private static EstimateDto Map(Repair repair, Estimate e) => new()
        {
            Id = e.Id,
            RepairId = repair.Id,
            RepairStatus = repair.Status,
            Status = e.Status,
            LaborCost = e.LaborCost,
            TotalCost = e.TotalCost,
            RequiresPartsWait = e.RequiresPartsWait,
            EstimatedWaitDays = e.EstimatedWaitDays,
            CreatedAt = e.CreatedAt,
            DecidedAt = e.DecidedAt,
            DecisionNote = e.DecisionNote,
            Items = e.Items.Select(i => new EstimateItemDto
            {
                PartId = i.PartId,
                Description = i.Description,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                LineTotal = i.Quantity * i.UnitPrice
            }).ToList()
        };
    }
}
