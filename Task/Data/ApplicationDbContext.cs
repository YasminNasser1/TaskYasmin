using Microsoft.EntityFrameworkCore;
using Task.Data.Entites;

namespace Task.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Trainer> Trainers => Set<Trainer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Trainer>(entity =>
            {
                entity.Property(t => t.Name).HasMaxLength(100).IsRequired();
                entity.Property(t => t.Email).HasMaxLength(150).IsRequired();
                entity.Property(t => t.Phone).HasMaxLength(20).IsRequired();

                entity.HasIndex(t => t.Email).IsUnique();
                entity.HasIndex(t => t.Phone).IsUnique();

                entity.OwnsOne(t => t.Address, address =>
                {
                    address.Property(a => a.Street).HasMaxLength(100).IsRequired();
                    address.Property(a => a.City).HasMaxLength(100).IsRequired();
                });
            });
        }
    }
}
