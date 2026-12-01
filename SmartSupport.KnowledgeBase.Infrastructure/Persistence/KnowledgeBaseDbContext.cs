using Microsoft.EntityFrameworkCore;
using SmartSupport.KnowledgeBase.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Infrastructure.Persistence
{
    public class KnowledgeBaseDbContext : DbContext
    {
        public KnowledgeBaseDbContext(
            DbContextOptions<KnowledgeBaseDbContext> options)
            : base(options)
        {
        }

        public DbSet<Document> Documents => Set<Document>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(KnowledgeBaseDbContext).Assembly);
        }
    }
}
