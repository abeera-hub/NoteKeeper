
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Models;

namespace NoteKeeper.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Notebook> Notebooks { get; set; }

    public DbSet<NotePage> NotePages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Existing Notebooks table configuration
        modelBuilder.Entity<Notebook>(entity =>
        {
            entity.ToTable("Notebooks");

            entity.HasKey(n => n.Id);

            entity.Property(n => n.Title)
                  .HasMaxLength(200)
                  .IsRequired();

            entity.Property(n => n.Description);

            entity.Property(n => n.UserId)
                  .HasMaxLength(450)
                  .IsRequired();
        });

        // NotePages table configuration
        modelBuilder.Entity<NotePage>(entity =>
        {
            entity.ToTable("NotePages");

            entity.HasKey(n => n.Id);

            entity.Property(n => n.Title)
                  .HasMaxLength(200)
                  .IsRequired();

            entity.Property(n => n.UserId)
                  .HasMaxLength(450)
                  .IsRequired();
        });
    }
}
