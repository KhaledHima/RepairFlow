using Microsoft.EntityFrameworkCore;
using RepairFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Infrastructure.Persistence
{
    public class RepairFlowDbContext : DbContext
    {
        public RepairFlowDbContext(DbContextOptions<RepairFlowDbContext>options) : base(options) 
        {
        }
        public DbSet<User> Users => Set<User>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<DeviceType> DeviceTypes => Set<DeviceType>();
        public DbSet<Device> Devices => Set<Device>();
        public DbSet<Repair> Repairs => Set<Repair>();
        public DbSet<RepairStatusHistory> RepairStatusesHistories => Set<RepairStatusHistory>();
        public DbSet<Diagnosis> Diagnoses => Set<Diagnosis>();
        public DbSet<Estimate> Estimates => Set<Estimate>();
        public DbSet<EstimateItem> EstimateItems => Set<EstimateItem>();
        public DbSet<PartCategory> PartCategories => Set<PartCategory>();
        public DbSet<Part> Parts => Set<Part>();
        public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
        public DbSet<RepairPartUsage> RepairPartUsages => Set<RepairPartUsage>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
        public DbSet<Warranty> Warranties => Set<Warranty>();
        public DbSet<WarrantyClaim> WarrantyClaims => Set<WarrantyClaim>();
        public DbSet<Attachment> Attachments => Set<Attachment>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
          modelBuilder.ApplyConfigurationsFromAssembly(typeof(RepairFlowDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}
