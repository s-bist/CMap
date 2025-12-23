using Microsoft.EntityFrameworkCore;
using Cmap.DataAccess.Entities; // Ensure this matches your Entities folder namespace

namespace Cmap.DataAccess.Context;

public class CmapDbContext : DbContext
{
    public CmapDbContext(DbContextOptions<CmapDbContext> options) : base(options)
    {
    }

    // Register your Tables
    public DbSet<Client> Clients { get; set; }
    public DbSet<Competency> Competencies { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<CompetencyRole> CompetencyRole { get; set; }
    public DbSet<RoleUser> RoleUser { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. Configure Composite Primary Key for CompetencyRole (Many-to-Many)
        modelBuilder.Entity<CompetencyRole>()
            .HasKey(cr => new { cr.CompetenciesId, cr.RoleId });

        // 2. Configure Composite Primary Key for RoleUser (Many-to-Many)
        modelBuilder.Entity<RoleUser>()
            .HasKey(ru => new { ru.RolesId, ru.UserId });

        // 3. Define Relationships for CompetencyRole
        modelBuilder.Entity<CompetencyRole>()
            .HasOne(cr => cr.Competency)
            .WithMany(c => c.CompetencyRoles)
            .HasForeignKey(cr => cr.CompetenciesId);

        modelBuilder.Entity<CompetencyRole>()
            .HasOne(cr => cr.Role)
            .WithMany(r => r.CompetencyRoles)
            .HasForeignKey(cr => cr.RoleId);

        // 4. Define Relationships for RoleUser
        modelBuilder.Entity<RoleUser>()
            .HasOne(ru => ru.Role)
            .WithMany(r => r.RoleUsers)
            .HasForeignKey(ru => ru.RolesId);

        modelBuilder.Entity<RoleUser>()
            .HasOne(ru => ru.User)
            .WithMany(u => u.RoleUsers)
            .HasForeignKey(ru => ru.UserId);

        base.OnModelCreating(modelBuilder);
    }
}