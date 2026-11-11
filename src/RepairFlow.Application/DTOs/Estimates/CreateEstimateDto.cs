using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RepairFlow.Application.DTOs.Estimates
{
    public class CreateEstimateDto
    {
        [Range(typeof(decimal), "0", "1000000")]
        public decimal LaborCost { get; set; }

        public List<EstimateItemInputDto> Items { get; set; } = new();

        [Range(1, 365)]
        public int? EstimatedWaitDays { get; set; }
    }

    public class EstimateItemInputDto
    {
        [Required]
        public int PartId { get; set; }

        [Range(1, 1000)]
        public int Quantity { get; set; }
    }

    public class RejectEstimateDto
    {
        [Required, MaxLength(500)] 
        public string Reason { get; set; } = string.Empty;
    }
}
