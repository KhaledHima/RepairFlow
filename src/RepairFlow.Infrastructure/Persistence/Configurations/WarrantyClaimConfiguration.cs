using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class WarrantyClaimConfiguration : IEntityTypeConfiguration<WarrantyClaim>
    {
        public void Configure(EntityTypeBuilder<WarrantyClaim> builder)
        {
            builder.Property(c => c.Description).IsRequired().HasMaxLength(2000);

            builder.HasOne(c => c.Warranty)
                .WithMany(w => w.Claims)
                .HasForeignKey(c => c.WarrantyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.NewRepair)
                .WithMany()
                .HasForeignKey(c => c.NewRepairId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
        }
    }
}