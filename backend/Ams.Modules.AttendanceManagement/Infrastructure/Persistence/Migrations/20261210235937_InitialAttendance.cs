using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ams.Modules.AttendanceManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "attendance");

            migrationBuilder.CreateTable(
                name: "attendance_records",
                schema: "attendance",
                columns: table => new
                {
                    attendance_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    student_id = table.Column<Guid>(type: "uuid", nullable: false),
                    module_occurrence_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendance_records", x => x.attendance_record_id);
                    table.CheckConstraint("check_attendance_records_status", "status IN ('Present', 'Absent', 'AuthorisedAbsence', 'LateArrival', 'LeftEarly', 'NotRecorded')");
                });

            migrationBuilder.CreateTable(
                name: "attendance_audit_logs",
                schema: "attendance",
                columns: table => new
                {
                    audit_log_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attendance_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    previous_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    new_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reason_category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reason_explanation = table.Column<string>(type: "text", nullable: true),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    changed_by_name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    changed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendance_audit_logs", x => x.audit_log_id);
                    table.CheckConstraint("check_attendance_audit_logs_new_status", "new_status IN ('Present', 'Absent', 'AuthorisedAbsence', 'LateArrival', 'LeftEarly', 'NotRecorded')");
                    table.CheckConstraint("check_attendance_audit_logs_other_explanation", "reason_category <> 'Other' OR reason_explanation IS NOT NULL");
                    table.CheckConstraint("check_attendance_audit_logs_previous_status", "previous_status IN ('Present', 'Absent', 'AuthorisedAbsence', 'LateArrival', 'LeftEarly', 'NotRecorded')");
                    table.CheckConstraint("check_attendance_audit_logs_reason_category", "reason_category IN ('RegistrationError', 'TechnicalProblem', 'LateArrival', 'AuthorisedAbsence', 'IncorrectClassOrStudent', 'Other')");
                    table.ForeignKey(
                        name: "FK_attendance_audit_logs_attendance_records_attendance_record_~",
                        column: x => x.attendance_record_id,
                        principalSchema: "attendance",
                        principalTable: "attendance_records",
                        principalColumn: "attendance_record_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "index_attendance_audit_logs_record_changed_at",
                schema: "attendance",
                table: "attendance_audit_logs",
                columns: new[] { "attendance_record_id", "changed_at" });

            migrationBuilder.CreateIndex(
                name: "index_attendance_records_module_student",
                schema: "attendance",
                table: "attendance_records",
                columns: new[] { "module_occurrence_id", "student_id" });

            migrationBuilder.CreateIndex(
                name: "uq_attendance_records_session_student",
                schema: "attendance",
                table: "attendance_records",
                columns: new[] { "session_id", "student_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "attendance_audit_logs",
                schema: "attendance");

            migrationBuilder.DropTable(
                name: "attendance_records",
                schema: "attendance");
        }
    }
}
