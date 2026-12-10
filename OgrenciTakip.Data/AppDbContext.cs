using Microsoft.EntityFrameworkCore;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<CoachStudentAssignment> CoachStudentAssignments => Set<CoachStudentAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            // NOCASE: e-posta büyük/küçük harf farkını yok sayar (Ali@x.com = ali@x.com)
            e.Property(u => u.Email).IsRequired().HasMaxLength(150).UseCollation("NOCASE");
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.PasswordHash).IsRequired();
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            e.HasOne(u => u.StudentProfile)
             .WithOne(s => s.User)
             .HasForeignKey<StudentProfile>(s => s.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StudentProfile>(e =>
        {
            e.Property(s => s.StudentNumber).IsRequired().HasMaxLength(30);
            e.HasIndex(s => s.StudentNumber).IsUnique();
        });

        modelBuilder.Entity<CoachStudentAssignment>(e =>
        {
            e.HasOne(a => a.Coach)
             .WithMany()
             .HasForeignKey(a => a.CoachId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.StudentProfile)
             .WithMany(s => s.Assignments)
             .HasForeignKey(a => a.StudentProfileId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(a => new { a.CoachId, a.StudentProfileId }).IsUnique();
        });
    }
}
