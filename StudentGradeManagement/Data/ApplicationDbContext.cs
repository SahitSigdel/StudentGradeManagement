using Microsoft.EntityFrameworkCore;
using StudentGradeManagement.Models;

namespace StudentGradeManagement.Data;

/// <summary>
/// The bridge between the C# model classes and the SQLite database.
/// Authentication uses one table: Users.
/// </summary>
public class  ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureUsers(modelBuilder);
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
}
