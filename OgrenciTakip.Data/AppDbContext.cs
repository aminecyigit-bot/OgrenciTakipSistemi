using Microsoft.EntityFrameworkCore;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<CoachStudentAssignment> CoachStudentAssignments => Set<CoachStudentAssignment>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<StudyLog> StudyLogs => Set<StudyLog>();
    public DbSet<AiQuiz> AiQuizzes => Set<AiQuiz>();
    public DbSet<AiQuestion> AiQuestions => Set<AiQuestion>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.FullName).IsRequired().HasMaxLength(100);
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

        modelBuilder.Entity<Course>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(100).UseCollation("NOCASE");
            e.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<Topic>(e =>
        {
            e.Property(t => t.Name).IsRequired().HasMaxLength(100).UseCollation("NOCASE");
            e.HasOne(t => t.Course)
             .WithMany(c => c.Topics)
             .HasForeignKey(t => t.CourseId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(t => new { t.CourseId, t.Name }).IsUnique();
        });

        modelBuilder.Entity<StudyLog>(e =>
        {
            e.Property(l => l.Note).HasMaxLength(300);
            e.HasOne(l => l.StudentProfile)
             .WithMany()
             .HasForeignKey(l => l.StudentProfileId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(l => l.Topic)
             .WithMany()
             .HasForeignKey(l => l.TopicId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(l => new { l.StudentProfileId, l.StudyDate });
        });

        modelBuilder.Entity<AiQuiz>(e =>
        {
            e.Property(q => q.Difficulty).IsRequired().HasMaxLength(20);
            e.HasOne(q => q.StudentProfile)
             .WithMany()
             .HasForeignKey(q => q.StudentProfileId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(q => q.Topic)
             .WithMany()
             .HasForeignKey(q => q.TopicId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AiQuestion>(e =>
        {
            e.Property(q => q.QuestionText).IsRequired();
            e.Property(q => q.CorrectOption).IsRequired().HasMaxLength(5);
            e.HasOne(q => q.AiQuiz)
             .WithMany(z => z.Questions)
             .HasForeignKey(q => q.AiQuizId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ExamResult>(e =>
        {
            e.Property(x => x.ExamName).IsRequired().HasMaxLength(120);
            e.Property(x => x.ExamType).IsRequired().HasMaxLength(20); e.Property(x => x.Field).HasMaxLength(30);
            e.HasOne(x => x.StudentProfile)
             .WithMany()
             .HasForeignKey(x => x.StudentProfileId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.StudentProfileId, x.ExamDate });
        });
    }
}

