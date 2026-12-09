using Ams.Modules.AcademicStructureAndSync.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ams.Modules.AcademicStructureAndSync.Infrastructure.Persistence;

internal sealed class AcademicDbContext : DbContext {
    public AcademicDbContext(DbContextOptions<AcademicDbContext> options) : base(options) {}

    public DbSet<ModuleOccurrence> ModuleOccurrences => Set<ModuleOccurrence>();
    public DbSet<TeachingGroup> TeachingGroups => Set<TeachingGroup>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<TeachingSession> TeachingSessions => Set<TeachingSession>();
    public DbSet<ModuleEnrolment> ModuleEnrolments => Set<ModuleEnrolment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.HasDefaultSchema("academic");

        modelBuilder.Entity<ModuleOccurrence>(entity => {
            entity.ToTable("module_occurrences", "academic");

            entity.HasKey(m => m.ModuleOccurrenceId);
            entity.Property(m => m.ModuleOccurrenceId).HasColumnName("module_occurrence_id").ValueGeneratedNever();
            entity.Property(m => m.ModuleCode).HasColumnName("module_code").HasMaxLength(20).IsRequired();
            entity.Property(m => m.ModuleTitle).HasColumnName("module_title").HasMaxLength(120).IsRequired();
            entity.Property(m => m.AcademicYear).HasColumnName("academic_year").HasMaxLength(9).IsRequired();
            entity.Property(m => m.Semester).HasColumnName("semester").HasMaxLength(20).IsRequired();
            entity.Property(m => m.ModuleLeaderUniversityId).HasColumnName("module_leader_university_id").HasMaxLength(20).IsRequired();
            entity.HasIndex(m => new { m.ModuleCode, m.AcademicYear, m.Semester }).IsUnique().HasDatabaseName("uq_module_occurrences_code_year_semester");
        });

        modelBuilder.Entity<Student>(entity => {
            entity.ToTable("students", "academic");

            entity.HasKey(s => s.StudentId);
            entity.Property(s => s.StudentId).HasColumnName("student_id").ValueGeneratedNever();
            entity.Property(s => s.UniversityId).HasColumnName("university_id").HasMaxLength(20).IsRequired();
            entity.Property(s => s.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.Property(s => s.FullName).HasColumnName("full_name").HasMaxLength(120).IsRequired();
            entity.HasIndex(s => s.UniversityId).IsUnique().HasDatabaseName("uq_students_university_id");
            entity.HasIndex(s => s.Email).IsUnique().HasDatabaseName("uq_students_email");
        });

        modelBuilder.Entity<TeachingGroup>(entity => {
            entity.ToTable("teaching_groups", "academic");

            entity.HasKey(g => g.TeachingGroupId);
            entity.Property(g => g.TeachingGroupId).HasColumnName("teaching_group_id").ValueGeneratedNever();
            entity.Property(g => g.ModuleOccurrenceId).HasColumnName("module_occurrence_id").IsRequired();
            entity.Property(g => g.GroupName).HasColumnName("group_name").HasMaxLength(50).IsRequired();
            entity.HasIndex(g => new { g.ModuleOccurrenceId, g.GroupName }).IsUnique().HasDatabaseName("uq_teaching_groups_module_name");
            entity.HasOne<ModuleOccurrence>().WithMany().HasForeignKey(g => g.ModuleOccurrenceId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ModuleEnrolment>(entity => {
            entity.ToTable("module_enrolments", "academic");

            entity.HasKey(e => e.EnrolmentId);
            entity.Property(e => e.EnrolmentId).HasColumnName("enrolment_id").ValueGeneratedNever();
            entity.Property(e => e.ModuleOccurrenceId).HasColumnName("module_occurrence_id").IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(e => e.TeachingGroupId).HasColumnName("teaching_group_id");
            entity.HasIndex(e => new { e.ModuleOccurrenceId, e.StudentId }).IsUnique().HasDatabaseName("uq_module_enrolments_module_student");
            entity.HasOne<ModuleOccurrence>().WithMany().HasForeignKey(e => e.ModuleOccurrenceId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Student>().WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<TeachingGroup>().WithMany().HasForeignKey(e => e.TeachingGroupId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<TeachingSession>(entity => {
            entity.ToTable("teaching_sessions", "academic");

            entity.HasKey(s => s.SessionId);
            entity.Property(s => s.SessionId).HasColumnName("session_id").ValueGeneratedNever();
            entity.Property(s => s.ModuleOccurrenceId).HasColumnName("module_occurrence_id").IsRequired();
            entity.Property(s => s.TeachingGroupId).HasColumnName("teaching_group_id");
            entity.Property(s => s.TutorUniversityId).HasColumnName("tutor_university_id").HasMaxLength(20).IsRequired();
            entity.Property(s => s.SessionTitle).HasColumnName("session_title").HasMaxLength(120).IsRequired();
            entity.Property(s => s.SessionType).HasColumnName("session_type").HasMaxLength(20).IsRequired();
            entity.Property(s => s.TeachingWeek).HasColumnName("teaching_week").IsRequired();
            entity.Property(s => s.StartTime).HasColumnName("start_time").IsRequired();
            entity.Property(s => s.EndTime).HasColumnName("end_time").IsRequired();
            entity.Property(s => s.IsCompleted).HasColumnName("is_completed").IsRequired();
            entity.HasIndex(s => new { s.TutorUniversityId, s.StartTime }).HasDatabaseName("index_teaching_sessions_tutor_start_time");
            entity.HasIndex(s => new { s.ModuleOccurrenceId, s.StartTime }).HasDatabaseName("index_teaching_sessions_module_start_time");
            entity.HasOne<ModuleOccurrence>().WithMany().HasForeignKey(s => s.ModuleOccurrenceId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<TeachingGroup>().WithMany().HasForeignKey(s => s.TeachingGroupId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}