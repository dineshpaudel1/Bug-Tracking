using BugTrackingSystem.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BugTrackingSystem.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Bug> Bugs { get; set; }
    public DbSet<BugAttachment> BugAttachments { get; set; }
    public DbSet<BugComment> BugComments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure Bug entity
        builder.Entity<Bug>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Description).IsRequired();
            entity.Property(b => b.ReproductionSteps).IsRequired();
            entity.Property(b => b.Severity).IsRequired();
            entity.Property(b => b.Status).IsRequired();

            // Relationships
            entity.HasOne(b => b.ReportedBy)
                .WithMany(u => u.ReportedBugs)
                .HasForeignKey(b => b.ReportedById)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.AssignedTo)
                .WithMany(u => u.AssignedBugs)
                .HasForeignKey(b => b.AssignedToId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(b => b.Attachments)
                .WithOne(a => a.Bug)
                .HasForeignKey(a => a.BugId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(b => b.Comments)
                .WithOne(c => c.Bug)
                .HasForeignKey(c => c.BugId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure BugAttachment entity
        builder.Entity<BugAttachment>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.FileName).IsRequired().HasMaxLength(255);
            entity.Property(a => a.FilePath).IsRequired().HasMaxLength(500);
            entity.Property(a => a.ContentType).IsRequired().HasMaxLength(100);
        });

        // Configure BugComment entity
        builder.Entity<BugComment>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Content).IsRequired();

            entity.HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure ApplicationUser
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName).HasMaxLength(100);
        });
    }
}
