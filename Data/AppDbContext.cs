namespace LibraryApplication.Data
{
    using LibraryApplication.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using System.Reflection.Emit;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<BookIssue> BookIssues { get; set; }
        public DbSet<Log> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);

                entity.Property(b => b.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(b => b.IsAvailable)
                      .IsRequired();
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Name)
                      .IsRequired()
                      .HasMaxLength(150);
            });

            modelBuilder.Entity<BookIssue>(entity =>
            {
                entity.HasKey(bi => bi.Id);

                entity.Property(bi => bi.IssuedAt)
                      .IsRequired();

                entity.HasOne<Book>()
                      .WithMany()
                      .HasForeignKey(bi => bi.BookId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(bi => bi.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(bi => bi.BookId);
                entity.HasIndex(bi => bi.UserId);
            });

            modelBuilder.Entity<Log>(entity =>
            {
                entity.HasKey(l => l.Id);

                entity.Property(l => l.Message)
                      .IsRequired()
                      .HasMaxLength(500);

                entity.Property(l => l.CreatedAt)
                      .IsRequired();
            });
        }
    }
}
