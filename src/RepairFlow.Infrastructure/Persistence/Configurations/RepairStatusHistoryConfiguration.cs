using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class RepairStatusHistoryConfiguration : IEntityTypeConfiguration<RepairStatusHistory>
    {
        public void Configure(EntityTypeBuilder<RepairStatusHistory> builder)
        {
            builder.HasOne(h => h.Repair)
                .WithMany(r => r.StatusHistory)
                .HasForeignKey(h => h.RepairId)
                .OnDelete(DeleteBehavior.Cascade);  // history belongs entirely to its repair

            builder.HasOne(h => h.ActorUser)
                .WithMany()
                .HasForeignKey(h => h.ActorUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
