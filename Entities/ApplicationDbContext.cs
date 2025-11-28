using Microsoft.EntityFrameworkCore;

namespace dwp_ai.Entities;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Documents> Documents { get; set; }
    public DbSet<ActivityLogs> ActivityLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Documents>(entity =>
        {
            entity.HasKey(e => e.Id);
                
            entity.HasIndex(e => e.CreatedAt)
                .IsDescending();
                
            entity.HasIndex(e => e.IsDeleted);

            entity.HasOne(e => e.ParentDocument)
                .WithMany()
                .HasForeignKey(e => e.ParentDocumentId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        modelBuilder.Entity<ActivityLogs>(entity =>
        {
            entity.HasKey(e => e.Id);
                
            entity.HasIndex(e => new { e.UserId, e.Timestamp })
                .IsDescending(false, true);
                
            entity.HasIndex(e => e.Timestamp)
                .IsDescending();
                
            entity.HasIndex(e => new { e.Action, e.Timestamp })
                .IsDescending(false, true);
                
            entity.HasIndex(e => new { e.EntityType, e.EntityId, e.Timestamp })
                .IsDescending(false, false, true);
        });
    }
}