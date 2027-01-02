using Microsoft.EntityFrameworkCore;
using StudentGradeManagement.Models;

namespace StudentGradeManagement.Data;

/// <summary>
/// The bridge between the C# model classes and the SQLite database.
/// It stores the teacher account, student records, subjects and assessment components.
/// </summary>
public class  ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<AssessmentComponent> AssessmentComponents => Set<AssessmentComponent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureUsers(modelBuilder);
        ConfigureStudents(modelBuilder);
        ConfigureSubjects(modelBuilder);
    }

    /// <summary>
    /// Saves the changes and then forgets the tracked objects, so the next edit always
    /// starts from fresh data. If saving fails, the tracker is cleared too, so the same
    /// bad change is never saved again by accident.
    /// </summary>
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        try
        {
            var changes = base.SaveChanges(acceptAllChangesOnSuccess);
            ChangeTracker.Clear();
            return changes;
        }
        catch
        {
            ChangeTracker.Clear();
            throw;
        }
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(u => u.UserId);

            // Unique usernames. NOCASE makes "Teacher" and "teacher" count as the same name.
            entity.Property(u => u.Username)
                .IsRequired().HasMaxLength(50).UseCollation("NOCASE");
            entity.HasIndex(u => u.Username).IsUnique();

            entity.Property(u => u.PasswordHash).IsRequired();

            // The PIN requirement: the column is called PIN, and it stores only the hash.
            entity.Property(u => u.PinHash).HasColumnName("PIN").IsRequired();

            entity.Property(u => u.Role).IsRequired().HasMaxLength(30);
            entity.Property(u => u.SecurityQuestion).IsRequired().HasMaxLength(200);
            entity.Property(u => u.SecurityAnswerHash).IsRequired();
        });
    }

    private static void ConfigureStudents(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");
            entity.HasKey(s => s.StudentId);

            // Unique student numbers. NOCASE makes "STU-001" and "stu-001" count as the same number.
            entity.Property(s => s.StudentNumber)
                .IsRequired().HasMaxLength(20).UseCollation("NOCASE");
            entity.HasIndex(s => s.StudentNumber).IsUnique();

            entity.Property(s => s.FullName).IsRequired().HasMaxLength(100);
            entity.Property(s => s.Gender).IsRequired().HasMaxLength(20);
            entity.Property(s => s.Email).IsRequired().HasMaxLength(120);
            entity.Property(s => s.Phone).IsRequired().HasMaxLength(30);
            entity.Property(s => s.Programme).IsRequired().HasMaxLength(100);
            entity.Property(s => s.EnrollmentDate).IsRequired();
        });
    }

    private static void ConfigureSubjects(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Subject>(entity =>
        {
            entity.ToTable("Subjects");
            entity.HasKey(s => s.SubjectId);

            // Unique subject codes. NOCASE makes "CS-201" and "cs-201" count as the same code.
            entity.Property(s => s.Code)
                .IsRequired().HasMaxLength(20).UseCollation("NOCASE");
            entity.HasIndex(s => s.Code).IsUnique();

            entity.Property(s => s.Name).IsRequired().HasMaxLength(100);

            entity.HasMany(s => s.Components)
                .WithOne(c => c.Subject)
                .HasForeignKey(c => c.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AssessmentComponent>(entity =>
        {
            entity.ToTable("AssessmentComponents");
            entity.HasKey(c => c.ComponentId);

            entity.Property(c => c.Name)
                .IsRequired().HasMaxLength(100).UseCollation("NOCASE");
            entity.Property(c => c.Type)
                .IsRequired().HasMaxLength(40).UseCollation("NOCASE");

            entity.Property(c => c.MaxMarks).IsRequired();
            entity.Property(c => c.WeightPercent).IsRequired();

            // Duplicate guard: one component per name and per type inside a subject.
            entity.HasIndex(c => new { c.SubjectId, c.Name }).IsUnique();
            entity.HasIndex(c => new { c.SubjectId, c.Type }).IsUnique();
        });
    }
}
