using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class EstimateItemConfiguration : IEntityTypeConfiguration<EstimateItem>
    {
        public void Configure(EntityTypeBuilder<EstimateItem> builder)
        {
            builder.Property(e => e.UnitPrice)
                .HasColumnType("decimal(10,2)");

            builder.HasOne(e => e.Estimate)
                .WithMany(est => est.Items)
                .HasForeignKey(e => e.EstimateId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder.HasOne(e => e.Part)
                .WithMany()
                .HasForeignKey(e => e.PartId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
        }
    }
}
