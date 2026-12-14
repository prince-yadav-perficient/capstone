using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using OpsMind.Ai.Infrastructure.Persistence.Entities;

namespace OpsMind.Ai.Infrastructure.Persistence.Contexts
{
    public class MongoContext : DbContext
    {
        public MongoContext(DbContextOptions<MongoContext> options) : base(options)
        {
            Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
        }

        public DbSet<ChatDbo> chats { get; set; }
        public DbSet<OrderTriageDocumentDbo> orderTriageDocuments { get; set; }
        public DbSet<OrderTriageOrderDbo> orderTriageOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChatDbo>((entity) =>
            {
                entity.Property(x => x.Id)
                    .ValueGeneratedOnAdd();
                entity.HasKey(x => x.Id);
            });

            modelBuilder.Entity<OrderTriageDocumentDbo>(entity =>
            {
                entity.Property(x => x.Id).ValueGeneratedOnAdd();
                entity.HasKey(x => x.Id);
            });

            modelBuilder.Entity<OrderTriageOrderDbo>(entity =>
            {
                entity.Property(x => x.Id).ValueGeneratedOnAdd();
                entity.HasKey(x => x.Id);
                entity.Property(x => x.ResponseModelCallStatus)
                    .IsRequired(false);
            });


            base.OnModelCreating(modelBuilder);
        }
    }
}
