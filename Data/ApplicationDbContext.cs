using Microsoft.EntityFrameworkCore;
using ElectronicSignature.Models;

namespace ElectronicSignature.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    
    public DbSet<JurisdictionUnit> JurisdictionUnits { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Form> Forms { get; set; }
    public DbSet<FormStage> FormStages { get; set; }
    public DbSet<FormInstance> FormInstances { get; set; }
    public DbSet<ApprovalHistory> ApprovalHistory { get; set; }
    public DbSet<FormAttachment> FormAttachments { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<User>()
            .HasIndex(u => u.UserName)
            .IsUnique();
            
        modelBuilder.Entity<FormStage>()
            .HasOne(fs => fs.Form)
            .WithMany(f => f.FormStages)
            .HasForeignKey(fs => fs.FormId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<FormInstance>()
            .HasOne(fi => fi.Form)
            .WithMany(f => f.FormInstances)
            .HasForeignKey(fi => fi.FormId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<ApprovalHistory>()
            .HasOne(ah => ah.FormInstance)
            .WithMany(fi => fi.ApprovalHistories)
            .HasForeignKey(ah => ah.FormInstanceId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<FormAttachment>()
            .HasOne(fa => fa.FormInstance)
            .WithMany(fi => fi.FormAttachments)
            .HasForeignKey(fa => fa.FormInstanceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
