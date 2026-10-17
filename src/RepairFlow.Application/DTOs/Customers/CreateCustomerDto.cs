using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RepairFlow.Application.DTOs.Customers
{
    public class CreateCustomerDto
    {
        [Required , MaxLength(200)]
        public string FullName { get; set; } = string.Empty;
        [Required , MaxLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;
        [EmailAddress, MaxLength(256)]
        public string? Email { get; set; }
    }
}
