using Microsoft.EntityFrameworkCore;
using SmartSupport.Chat.Domain.Entities;

namespace SmartSupport.Chat.Infrastructure.Persistence
{
    public class ChatDbContext : DbContext
    {
        public ChatDbContext(DbContextOptions<ChatDbContext> options)
            : base(options)
        {
        }

        public DbSet<Conversation> Conversations => Set<Conversation>();

        public DbSet<Message> Messages => Set<Message>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Conversation>(builder =>
            {
                builder.ToTable("Conversations");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
                builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
                builder.HasIndex(x => new { x.TenantId, x.UserId, x.UpdatedAtUtc });

                builder.HasMany(x => x.Messages)
                    .WithOne(x => x.Conversation)
                    .HasForeignKey(x => x.ConversationId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Message>(builder =>
            {
                builder.ToTable("Messages");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
                builder.Property(x => x.Content).IsRequired();
                builder.Property(x => x.LlmProvider).HasMaxLength(50);
                builder.HasIndex(x => new { x.TenantId, x.ConversationId, x.CreatedAtUtc });
            });
        }
    }
}
