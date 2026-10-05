using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class RepairPartUsageConfiguration : IEntityTypeConfiguration<RepairPartUsage>
    {
        public void Configure(EntityTypeBuilder<RepairPartUsage> builder)
        {
            builder.Property(u => u.UnitPriceAtUsage).HasColumnType("decimal(10,2)");

            builder.HasOne(u => u.Repair)
                .WithMany(r => r.PartsUsed)
                .HasForeignKey(u => u.RepairId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(u => u.Part)
                .WithMany()
                .HasForeignKey(u => u.PartId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
