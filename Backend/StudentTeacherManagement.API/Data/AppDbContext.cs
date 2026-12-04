using Microsoft.EntityFrameworkCore;
using StudentTeacherManagement.API.DatabaseModels;

namespace StudentTeacherManagement.API.Data;

/// <summary>Code First context. The model is defined in C# and database schema is
/// created/updated through EF Core migrations.</summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Record> Records => Set<Record>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(120);
            entity.Property(x => x.DateOfBirth).IsRequired();
            entity.Property(x => x.Role).IsRequired().HasMaxLength(20);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(256);
            entity.HasIndex(x => x.Email).IsUnique().HasDatabaseName("UQ_Users_Email");
            entity.Property(x => x.PasswordHash).IsRequired().HasMaxLength(500);
            entity.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.HasCheckConstraint("CK_Users_Role", "[Role] IN ('Teacher', 'Student')");
        });

        modelBuilder.Entity<Record>(entity =>
        {
            entity.ToTable("Records");
            entity.HasKey(x => x.RecordId);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(160);
            entity.Property(x => x.Description).HasMaxLength(2000);
            entity.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.Records)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Records_Users");
        });

        // Demonstration seed rows. PasswordHash is intentionally not a usable credential.
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Name = "Demo Teacher", DateOfBirth = new DateOnly(1985, 1, 1), Role = "Teacher", Email = "teacher.demo@example.com", PasswordHash = "SEED_ONLY_CHANGE_PASSWORD", CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { UserId = 2, Name = "Demo Student", DateOfBirth = new DateOnly(2005, 1, 1), Role = "Student", Email = "student.demo@example.com", PasswordHash = "SEED_ONLY_CHANGE_PASSWORD", CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Record>().HasData(
            new Record { RecordId = 1, Title = "Welcome to Student Records", Description = "Sample record created by the Code First seed configuration.", CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = 1 }
        );
    }
}
