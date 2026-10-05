using RepairFlow.Domain.Enums;
using RepairFlow.Domain.Common;

using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Repair> AssignedRepairs { get; set; } = new List<Repair>();
    }
}
