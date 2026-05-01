using CorporateMemory.Application.Interfaces.Services;
using CorporateMemory.Domain.Common;
using CorporateMemory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Document = CorporateMemory.Domain.Entities.Document;

namespace CorporateMemory.Infrastucture.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly ICurrentTenantService _tenantService;
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options ,ICurrentTenantService currentTenantService)
         : base(options)
        {
            _tenantService = currentTenantService;
        
        }

        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentChunk> DocumentChunks { get; set; }
        public DbSet<TaskVectorRecord> TaskVectors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            // PostgreSQL'e vector extension'ını kurmasını söyler
            modelBuilder.HasPostgresExtension("vector");

            modelBuilder.Entity<TaskVectorRecord>(entity =>
            {
                // Embedding alanının vektör olduğunu ve boyutunu (Nomic için 768) belirtiyoruz
                entity.Property(e => e.Embedding).HasColumnType("vector(768)");
            });


            modelBuilder.Entity<Document>().HasQueryFilter(d => d.OrganizationId == _tenantService.TenantId);
            // DocumentChunk konfigürasyonu


        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<IMustHaveTenant>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        // Geliştirici unutsun umurumuzda değil, kasada ID varsa zorla yaz!
                        if (_tenantService.TenantId.HasValue)
                        {
                            entry.Entity.OrganizationId = _tenantService.TenantId.Value;
                        }
                        else
                        {
                            throw new Exception("OrganizationId olmadan Tenant tablolarına veri eklenemez!");
                        }
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }

}

