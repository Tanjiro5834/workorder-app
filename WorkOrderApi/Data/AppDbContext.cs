using Microsoft.EntityFrameworkCore;
using WorkOrderApi.Models;
using WorkOrderApp.Data.Configurations;

namespace WorkOrderApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<IncidentReport> IncidentReports => Set<IncidentReport>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Branch>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasData(
                new Branch { Id = 1, Name = "Main Branch" },
                new Branch { Id = 2, Name = "Gentri Branch" });
        });

        b.Entity<WorkOrder>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150).IsRequired();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Priority).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.CreatedAt)
                .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        });

        b.Entity<IncidentReport>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150).IsRequired();
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.ReportedBy).HasMaxLength(100);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Severity).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.CreatedAt)
                .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        });

        b.ApplyConfiguration(new UserConfiguration());
    }
}