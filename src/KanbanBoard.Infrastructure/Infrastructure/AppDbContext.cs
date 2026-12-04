using KanbanBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KanbanBoard.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Board> Boards => Set<Board>();
    public DbSet<BoardColumn> BoardColumns => Set<BoardColumn>();
    public DbSet<Card> Cards => Set<Card>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Email).IsRequired().HasMaxLength(256);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
            e.Property(u => u.DisplayName).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Board>(e =>
        {
            e.Property(b => b.Name).IsRequired().HasMaxLength(100);
            e.HasOne(b => b.Owner)
             .WithMany(u => u.Boards)
             .HasForeignKey(b => b.OwnerId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BoardColumn>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.HasOne(c => c.Board)
             .WithMany(b => b.Columns)
             .HasForeignKey(c => c.BoardId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Card>(e =>
        {
            e.Property(c => c.Title).IsRequired().HasMaxLength(200);
            e.Property(c => c.Description).HasMaxLength(2000);
            e.HasOne(c => c.Column)
             .WithMany(c => c.Cards)
             .HasForeignKey(c => c.ColumnId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}