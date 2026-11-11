using RepairFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Application.DTOs.Estimates
{
    public class EstimateDto
    {
        public int Id { get; set; }
        public int RepairId { get; set; }
        public RepairStatus RepairStatus { get; set; }
        public EstimateStatus Status { get; set; }
        public decimal LaborCost { get; set; }
        public decimal TotalCost { get; set; }
        public bool RequiresPartsWait { get; set; }
        public int? EstimatedWaitDays { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DecidedAt { get; set; }
        public string? DecisionNote { get; set; }
        public List<EstimateItemDto> Items { get; set; } = new();
    }

    public class EstimateItemDto
    {
        public int? PartId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
