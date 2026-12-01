using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSupport.KnowledgeBase.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Infrastructure.Persistence.Configurations
{
    public class DocumentConfiguration
    : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TenantId)
                .IsRequired();

            builder.Property(x => x.FileName)
                .IsRequired();

            builder.Property(x => x.StoredFileName)
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.TenantId,
                x.CreatedAtUtc
            });

            builder.HasIndex(x => new
            {
                x.TenantId,
                x.Status
            });
        }
    }
}
