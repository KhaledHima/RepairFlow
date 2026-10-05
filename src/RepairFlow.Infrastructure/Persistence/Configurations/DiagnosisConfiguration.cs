using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class DiagnosisConfiguration : IEntityTypeConfiguration<Diagnosis>
    {
        public void Configure(EntityTypeBuilder<Diagnosis> builder)
        {
            builder.Property(d => d.Findings).IsRequired().HasMaxLength(2000);

            builder.HasOne(d => d.Repair)
                .WithMany(r => r.Diagnoses)
                .HasForeignKey(d => d.RepairId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.Technician)
                .WithMany()
                .HasForeignKey(d => d.TechnicianId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
