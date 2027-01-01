using RepairFlow.Application.Interfaces;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Application.Services.Repairs
{
    public class RepairAccessPolicy
    {
        private readonly ICurrentUser _user;
        private readonly IRepairRepository _repairs;

        public RepairAccessPolicy(ICurrentUser user, IRepairRepository repairs)
        {
            _user = user;
            _repairs = repairs;
        }

        private bool IsManagement => _user.IsInRole("Admin") || _user.IsInRole("Manager");

        public bool CanViewInternalNotes(Repair repair) => IsFrontDesk || CanWorkAsTechnician(repair);
        private bool IsFrontDesk => IsManagement || _user.IsInRole("Receptionist");

        public async Task<bool> CanViewAsync(Repair repair, CancellationToken ct)
        {
            if (IsFrontDesk) return true;
            if (_user.IsInRole("Technician")) return repair.AssignedTechnicianId == _user.UserId;
            if (_user.IsInRole("Customer")) return await OwnsAsync(repair, ct);
            return false;
        }

        public bool CanWorkAsTechnician(Repair repair) => IsManagement || (_user.IsInRole("Technician") && repair.AssignedTechnicianId == _user.UserId);

        public async Task<bool> CanActForCustomerAsync(Repair repair, CancellationToken ct) => IsFrontDesk || (_user.IsInRole("Customer") && await OwnsAsync(repair, ct));

        private async Task<bool> OwnsAsync(Repair repair, CancellationToken ct)
        {
            var ownerUserId = await _repairs.GetCustomerUserIdAsync(repair.CustomerId, ct);
            return ownerUserId is not null && ownerUserId == _user.UserId;
        }

    }
}
