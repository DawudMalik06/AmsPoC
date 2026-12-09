using Ams.Modules.AttendanceManagement.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ams.Modules.AttendanceManagement.Infrastructure.Persistence;

internal sealed class AttendanceDbContext : DbContext {
    //formats enum values for use in SQL queries.
    private static readonly string ValidStatuses = $"'{string.Join("', '", Enum.GetNames<AttendanceStatus>())}'";
    private static readonly string ValidReasons = $"'{string.Join("', '", Enum.GetNames<OverrideReasonCategory>())}'";

    public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options) : base(options) {}

    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<AttendanceAuditLog> AttendanceAuditLogs => Set<AttendanceAuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.HasDefaultSchema("attendance");

        modelBuilder.Entity<AttendanceRecord>(entity => {
            entity.ToTable("attendance_records", "attendance", table => {
                table.HasCheckConstraint("check_attendance_records_status", $"status IN ({ValidStatuses})");
            });

            entity.HasKey(r => r.AttendanceRecordId);
            entity.Property(r => r.AttendanceRecordId).HasColumnName("attendance_record_id").ValueGeneratedNever();
            entity.Property(r => r.SessionId).HasColumnName("session_id").IsRequired();
            entity.Property(r => r.StudentId).HasColumnName("student_id").IsRequired();
            entity.Property(r => r.ModuleOccurrenceId).HasColumnName("module_occurrence_id").IsRequired();
            entity.Property(r => r.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(r => r.UpdatedAt).HasColumnName("updated_at").IsRequired();
            entity.HasIndex(r => new { r.SessionId, r.StudentId }).IsUnique().HasDatabaseName("uq_attendance_records_session_student");
            entity.HasIndex(r => new { r.ModuleOccurrenceId, r.StudentId }).HasDatabaseName("index_attendance_records_module_student");
        });

        modelBuilder.Entity<AttendanceAuditLog>(entity => {
            entity.ToTable("attendance_audit_logs", "attendance", table => {
                table.HasCheckConstraint("check_attendance_audit_logs_previous_status", $"previous_status IN ({ValidStatuses})");
                table.HasCheckConstraint("check_attendance_audit_logs_new_status", $"new_status IN ({ValidStatuses})");
                table.HasCheckConstraint("check_attendance_audit_logs_reason_category", $"reason_category IN ({ValidReasons})");
                table.HasCheckConstraint("check_attendance_audit_logs_other_explanation", "reason_category <> 'Other' OR reason_explanation IS NOT NULL");
            });

            entity.HasKey(l => l.AuditLogId);
            entity.Property(l => l.AuditLogId).HasColumnName("audit_log_id").ValueGeneratedNever();
            entity.Property(l => l.AttendanceRecordId).HasColumnName("attendance_record_id").IsRequired();
            entity.Property(l => l.PreviousStatus).HasColumnName("previous_status").HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(l => l.NewStatus).HasColumnName("new_status").HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(l => l.ReasonCategory).HasColumnName("reason_category").HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(l => l.ReasonExplanation).HasColumnName("reason_explanation").HasColumnType("text");
            entity.Property(l => l.ChangedByUserId).HasColumnName("changed_by_user_id").IsRequired();
            entity.Property(l => l.ChangedByName).HasColumnName("changed_by_name").HasMaxLength(120).IsRequired();
            entity.Property(l => l.ChangedAt).HasColumnName("changed_at").IsRequired();
            entity.HasIndex(l => new { l.AttendanceRecordId, l.ChangedAt }).HasDatabaseName("index_attendance_audit_logs_record_changed_at");
            entity.HasOne<AttendanceRecord>().WithMany().HasForeignKey(l => l.AttendanceRecordId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}