using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
    {
        public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
        {
            builder.HasOne(t => t.Part)
                .WithMany(p => p.Transactions)
                .HasForeignKey(t => t.PartId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.RelatedRepair)
                .WithMany()
                .HasForeignKey(t => t.RelatedRepairId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            builder.HasOne(t => t.PerformedByUser)
                .WithMany()
                .HasForeignKey(t => t.PerformedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
