using BigsunAPIProject.Models;
using Microsoft.EntityFrameworkCore;

namespace BigsunAPIProject.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        public DbSet<OverdueBookSPResult> OverdueBooks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Book configuration
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.BookId);
                entity.HasIndex(e => e.ISBN).IsUnique();
                entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Author).IsRequired().HasMaxLength(255);
                entity.Property(e => e.ISBN).IsRequired().HasMaxLength(20);
                entity.Property(e => e.PublishedYear).IsRequired();
                entity.Property(e => e.AvailableCopies).IsRequired().HasDefaultValue(0);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
            });

            // Member configuration
            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(e => e.MemberId);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.JoinDate).HasDefaultValueSql("GETUTCDATE()");
            });

            // BorrowRecord configuration
            modelBuilder.Entity<BorrowRecord>(entity =>
            {
                entity.HasKey(e => e.BorrowId);
                entity.Property(e => e.BorrowDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.IsReturned).HasDefaultValue(false);

                // Relationships
                entity.HasOne(br => br.Book)
                      .WithMany(b => b.BorrowRecords)
                      .HasForeignKey(br => br.BookId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(br => br.Member)
                      .WithMany(m => m.BorrowRecords)
                      .HasForeignKey(br => br.MemberId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<OverdueBookSPResult>(entity =>
            {
                entity.HasNoKey(); // This makes it keyless
                entity.ToView(null); // Not mapped to a view
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}