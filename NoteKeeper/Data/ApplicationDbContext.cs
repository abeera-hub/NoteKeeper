
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NoteKeeper.Models;

namespace NoteKeeper.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Notebook> Notebooks { get; set; }

    public DbSet<NotePage> NotePages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Notebook>(entity =>
        {
            entity.ToTable("Notebooks");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.UserId)
                .HasMaxLength(450)
                .IsRequired();
        });

        modelBuilder.Entity<NotePage>(entity =>
        {
            entity.ToTable("NotePages");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.UserId)
                .HasMaxLength(450)
                .IsRequired();

            entity.Property(x => x.PaperStyle)
                .HasMaxLength(20)
                .HasDefaultValue("blank");

            entity.Property(x => x.IsFavorite)
                .HasDefaultValue(false);
        });
    }
}
