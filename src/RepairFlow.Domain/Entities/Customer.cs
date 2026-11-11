using RepairFlow.Domain.Common;
using RepairFlow.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }

        // not every customer has a portal account
        public int? UserId { get; private set; }
        public User? User { get; set; }

        public ICollection<Device> Devices { get; set; } = new List<Device>();


        public void LinkUser(int userId)
        {
            if (UserId is not null)
                throw new DomainRuleException("This customer already has a portal account.");
            UserId = userId;
        }
    }

}
