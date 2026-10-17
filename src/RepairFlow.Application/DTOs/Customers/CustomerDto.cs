using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Application.DTOs.Customers
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
