using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ams.Modules.AcademicStructureAndSync.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialAcademic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "academic");

            migrationBuilder.CreateTable(
                name: "module_occurrences",
                schema: "academic",
                columns: table => new
                {
                    module_occurrence_id = table.Column<Guid>(type: "uuid", nullable: false),
                    module_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    module_title = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    academic_year = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    semester = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    module_leader_university_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_module_occurrences", x => x.module_occurrence_id);
                });

            migrationBuilder.CreateTable(
                name: "students",
                schema: "academic",
                columns: table => new
                {
                    student_id = table.Column<Guid>(type: "uuid", nullable: false),
                    university_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    full_name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_students", x => x.student_id);
                });

            migrationBuilder.CreateTable(
                name: "teaching_groups",
                schema: "academic",
                columns: table => new
                {
                    teaching_group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    module_occurrence_id = table.Column<Guid>(type: "uuid", nullable: false),
                    group_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teaching_groups", x => x.teaching_group_id);
                    table.ForeignKey(
                        name: "FK_teaching_groups_module_occurrences_module_occurrence_id",
                        column: x => x.module_occurrence_id,
                        principalSchema: "academic",
                        principalTable: "module_occurrences",
                        principalColumn: "module_occurrence_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "module_enrolments",
                schema: "academic",
                columns: table => new
                {
                    enrolment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    module_occurrence_id = table.Column<Guid>(type: "uuid", nullable: false),
                    student_id = table.Column<Guid>(type: "uuid", nullable: false),
                    teaching_group_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_module_enrolments", x => x.enrolment_id);
                    table.ForeignKey(
                        name: "FK_module_enrolments_module_occurrences_module_occurrence_id",
                        column: x => x.module_occurrence_id,
                        principalSchema: "academic",
                        principalTable: "module_occurrences",
                        principalColumn: "module_occurrence_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_module_enrolments_students_student_id",
                        column: x => x.student_id,
                        principalSchema: "academic",
                        principalTable: "students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_module_enrolments_teaching_groups_teaching_group_id",
                        column: x => x.teaching_group_id,
                        principalSchema: "academic",
                        principalTable: "teaching_groups",
                        principalColumn: "teaching_group_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "teaching_sessions",
                schema: "academic",
                columns: table => new
                {
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    module_occurrence_id = table.Column<Guid>(type: "uuid", nullable: false),
                    teaching_group_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tutor_university_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    session_title = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    session_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    teaching_week = table.Column<short>(type: "smallint", nullable: false),
                    start_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    end_time = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    is_completed = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teaching_sessions", x => x.session_id);
                    table.ForeignKey(
                        name: "FK_teaching_sessions_module_occurrences_module_occurrence_id",
                        column: x => x.module_occurrence_id,
                        principalSchema: "academic",
                        principalTable: "module_occurrences",
                        principalColumn: "module_occurrence_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_teaching_sessions_teaching_groups_teaching_group_id",
                        column: x => x.teaching_group_id,
                        principalSchema: "academic",
                        principalTable: "teaching_groups",
                        principalColumn: "teaching_group_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_module_enrolments_student_id",
                schema: "academic",
                table: "module_enrolments",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "IX_module_enrolments_teaching_group_id",
                schema: "academic",
                table: "module_enrolments",
                column: "teaching_group_id");

            migrationBuilder.CreateIndex(
                name: "uq_module_enrolments_module_student",
                schema: "academic",
                table: "module_enrolments",
                columns: new[] { "module_occurrence_id", "student_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_module_occurrences_code_year_semester",
                schema: "academic",
                table: "module_occurrences",
                columns: new[] { "module_code", "academic_year", "semester" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_students_email",
                schema: "academic",
                table: "students",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_students_university_id",
                schema: "academic",
                table: "students",
                column: "university_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_teaching_groups_module_name",
                schema: "academic",
                table: "teaching_groups",
                columns: new[] { "module_occurrence_id", "group_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "index_teaching_sessions_module_start_time",
                schema: "academic",
                table: "teaching_sessions",
                columns: new[] { "module_occurrence_id", "start_time" });

            migrationBuilder.CreateIndex(
                name: "index_teaching_sessions_tutor_start_time",
                schema: "academic",
                table: "teaching_sessions",
                columns: new[] { "tutor_university_id", "start_time" });

            migrationBuilder.CreateIndex(
                name: "IX_teaching_sessions_teaching_group_id",
                schema: "academic",
                table: "teaching_sessions",
                column: "teaching_group_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "module_enrolments",
                schema: "academic");

            migrationBuilder.DropTable(
                name: "teaching_sessions",
                schema: "academic");

            migrationBuilder.DropTable(
                name: "students",
                schema: "academic");

            migrationBuilder.DropTable(
                name: "teaching_groups",
                schema: "academic");

            migrationBuilder.DropTable(
                name: "module_occurrences",
                schema: "academic");
        }
    }
}
