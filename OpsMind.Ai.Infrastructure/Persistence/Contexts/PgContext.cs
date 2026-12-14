using Microsoft.EntityFrameworkCore;
using OpsMind.Ai.Infrastructure.Persistence.Entities;
using OpsMind.Ai.Infrastructure.Services.Llm.Portkey;

namespace OpsMind.Ai.Infrastructure.Persistence.Contexts
{
    public class PgContext : DbContext
    {
        public PgContext(DbContextOptions<PgContext> options) : base(options)
        {

        }

        public DbSet<Rag> rag { get; set; }
        public DbSet<ProductDbo> products { get; set; }
        public DbSet<ChatTitleDbo> chats { get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension(PortkeyConstrant.VECTOR_EXTENSION);

            modelBuilder.Entity<Rag>((e) =>
            {
                e.Property(d => d.Embedding).HasColumnType(PortkeyConstrant.COLUMN_TYPE);
            });

            modelBuilder.Entity<ProductDbo>((e) =>
            {
                e.Property(d => d.Embedding).HasColumnType(PortkeyConstrant.COLUMN_TYPE);
            });

            modelBuilder.Entity<ChatTitleDbo>(e =>
            {
               e.HasKey(x=>x.Id); 
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
