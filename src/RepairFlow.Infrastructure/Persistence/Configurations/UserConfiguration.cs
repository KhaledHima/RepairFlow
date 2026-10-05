using Microsoft.EntityFrameworkCore;
using RepairFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);
            builder.HasIndex(u => u.Email).IsUnique();

            builder.HasMany(u => u.AssignedRepairs)
                .WithOne(r => r.AssignedTechnician)
                .HasForeignKey(r => r.AssignedTechnicianId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
