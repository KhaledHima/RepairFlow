using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class RepairConfiguration : IEntityTypeConfiguration<Repair>
    {
        public void Configure(EntityTypeBuilder<Repair> builder)
        {
            builder.Property(r => r.TrackingNumber)
                .IsRequired()
                .HasMaxLength(20);
            builder.HasIndex(r => r.TrackingNumber)
                .IsUnique();

            builder.Property(r => r.ReportedIssue)
                .IsRequired()
                .HasMaxLength(1000);
            builder.Property(r => r.CancellationFee).HasColumnType("decimal(10,2)");

            builder.HasOne(r => r.Device)
                .WithMany(d => d.Repairs)
                .HasForeignKey(r => r.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Customer)
                .WithMany()
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Invoice)
                .WithOne(i => i.Repair)
                .HasForeignKey<Invoice>(i => i.RepairId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Warranty)
                .WithOne(w => w.Repair)
                .HasForeignKey<Warranty>(w => w.RepairId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
