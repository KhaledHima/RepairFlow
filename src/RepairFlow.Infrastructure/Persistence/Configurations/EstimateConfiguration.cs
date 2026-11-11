using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class EstimateConfiguration : IEntityTypeConfiguration<Estimate>
    {
        public void Configure(EntityTypeBuilder<Estimate> builder)
        {
            builder.Property(e => e.LaborCost)
                .HasColumnType("decimal(10,2)");
            builder.Property(e => e.TotalCost)
                .HasColumnType("decimal(10,2)");

            builder.HasOne(e => e.Repair)
                .WithMany(r => r.Estimates)
                .HasForeignKey(e => e.RepairId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(e => e.DecisionNote).HasMaxLength(500);
        }
    }
}
