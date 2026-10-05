using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence.Configurations
{
    public class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
    {
        public void Configure(EntityTypeBuilder<Attachment> builder)
        {
            builder.Property(a => a.StoragePath).IsRequired();

            builder.HasOne(a => a.Repair)
                .WithMany(r => r.Attachments)
                .HasForeignKey(a => a.RepairId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.UploadedByUser)
                .WithMany()
                .HasForeignKey(a => a.UploadedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
