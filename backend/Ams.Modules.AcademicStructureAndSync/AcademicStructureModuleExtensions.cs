using Ams.Contracts.Academic;
using Ams.Modules.AcademicStructureAndSync.Domain;
using Ams.Modules.AcademicStructureAndSync.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ams.Modules.AcademicStructureAndSync;

public static class AcademicStructureModuleExtensions {
    public static IServiceCollection AddAcademicStructureModule(this IServiceCollection services, IConfiguration configuration) {
        services.AddDbContext<AcademicDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "academic")));

        services.AddScoped<IAcademicStructureQuery, EfAcademicStructureQuery>();

        return services;
    }

    public static async Task InitialiseAcademicStructureModuleAsync(this IServiceProvider services) {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AcademicDbContext>();
        await db.Database.MigrateAsync();

        if (await db.ModuleOccurrences.AnyAsync()) {
            return;
        }

        /*
         * 1111 = staff
         * 2222 = module occurrence
         * 3333 = teaching groups
         * 4444 = student
         * 5555 = module enrolments
         * 6666 = sessions
         * 7777 = records
         * 8888 = audit logs
        */

        var cs301Id = Guid.Parse("22222222-2222-2222-2222-222222222201");
        var cs302Id = Guid.Parse("22222222-2222-2222-2222-222222222202");
        var groupAId = Guid.Parse("33333333-3333-3333-3333-333333333301");
        var groupBId = Guid.Parse("33333333-3333-3333-3333-333333333302");
        var johnId = Guid.Parse("44444444-4444-4444-4444-444444444401");
        var aliceId = Guid.Parse("44444444-4444-4444-4444-444444444402");
        var samId = Guid.Parse("44444444-4444-4444-4444-444444444403");

        db.ModuleOccurrences.AddRange(
            new ModuleOccurrence {
                ModuleOccurrenceId = cs301Id,
                ModuleCode = "CS301",
                ModuleTitle = "Software Architecture",
                AcademicYear = "2026/27",
                Semester = "Semester 1",
                ModuleLeaderUniversityId = "ML001"
            },
            new ModuleOccurrence {  //outside scope of ML001 module leader to prove BR09
                ModuleOccurrenceId = cs302Id,
                ModuleCode = "CS302",
                ModuleTitle = "Machine Learning",
                AcademicYear = "2026/27",
                Semester = "Semester 1",
                ModuleLeaderUniversityId = "ML002"
            }
        );

        db.TeachingGroups.AddRange(
            new TeachingGroup { TeachingGroupId = groupAId, ModuleOccurrenceId = cs301Id, GroupName = "Group A" },
            new TeachingGroup { TeachingGroupId = groupBId, ModuleOccurrenceId = cs301Id, GroupName = "Group B" }
        );

        db.Students.AddRange(
            new Student { StudentId = johnId, UniversityId = "C00367", FullName = "John Smith", Email = "c00367@student.uni.ac.uk" },
            new Student { StudentId = aliceId, UniversityId = "C00368", FullName = "Alice Jones", Email = "c00368@student.uni.ac.uk" },
            new Student { StudentId = samId, UniversityId = "C00369", FullName = "Sam Owen", Email = "c00369@student.uni.ac.uk" }
        );

        db.ModuleEnrolments.AddRange(
            new ModuleEnrolment { EnrolmentId = Guid.Parse("55555555-5555-5555-5555-555555555501"), ModuleOccurrenceId = cs301Id, StudentId = johnId, TeachingGroupId = groupAId },
            new ModuleEnrolment { EnrolmentId = Guid.Parse("55555555-5555-5555-5555-555555555502"), ModuleOccurrenceId = cs301Id, StudentId = aliceId, TeachingGroupId = groupAId },
            new ModuleEnrolment { EnrolmentId = Guid.Parse("55555555-5555-5555-5555-555555555503"), ModuleOccurrenceId = cs301Id, StudentId = samId, TeachingGroupId = groupAId }
        );

        db.TeachingSessions.AddRange(
            MakeSession("66666666-6666-6666-6666-666666666602", cs301Id, null, "T002", "Week 2 Lecture", "Lecture", 2, new DateTimeOffset(2026, 10, 5, 10, 0, 0, TimeSpan.Zero)),
            MakeSession("66666666-6666-6666-6666-666666666603", cs301Id, null, "T002", "Week 3 Lecture", "Lecture", 3, new DateTimeOffset(2026, 10, 12, 10, 0, 0, TimeSpan.Zero)),
            MakeSession("66666666-6666-6666-6666-666666666604", cs301Id, null, "T002", "Week 4 Lecture", "Lecture", 4, new DateTimeOffset(2026, 10, 19, 10, 0, 0, TimeSpan.Zero)),
            MakeSession("66666666-6666-6666-6666-666666666605", cs301Id, null, "T002", "Week 5 Lecture", "Lecture", 5, new DateTimeOffset(2026, 10, 26, 10, 0, 0, TimeSpan.Zero)),
            MakeSession("66666666-6666-6666-6666-666666666606", cs301Id, null, "T002", "Week 6 Lecture", "Lecture", 6, new DateTimeOffset(2026, 11, 2, 10, 0, 0, TimeSpan.Zero)),
            MakeSession("66666666-6666-6666-6666-666666666607", cs301Id, null, "T002", "Week 7 Lecture", "Lecture", 7, new DateTimeOffset(2026, 11, 9, 10, 0, 0, TimeSpan.Zero)),
            MakeSession("66666666-6666-6666-6666-666666666608", cs301Id, null, "T002", "Week 8 Lecture", "Lecture", 8, new DateTimeOffset(2026, 11, 16, 10, 0, 0, TimeSpan.Zero)),
            MakeSession("66666666-6666-6666-6666-666666666609", cs301Id, groupAId, "T001", "Week 9 Lab", "Lab", 9, new DateTimeOffset(2026, 11, 21, 13, 0, 0, TimeSpan.Zero)),
            MakeSession("66666666-6666-6666-6666-666666666610", cs301Id, null, "T002", "Week 10 Lecture", "Lecture", 10, new DateTimeOffset(2026, 11, 26, 10, 0, 0, TimeSpan.Zero)),
            MakeSession("66666666-6666-6666-6666-666666666611", cs301Id, groupAId, "T001", "Week 10 Lab", "Lab", 10, new DateTimeOffset(2026, 11, 28, 13, 0, 0, TimeSpan.Zero)),

            //outside Dr J. Stones's scope (Group B) to prove BR08
            MakeSession("66666666-6666-6666-6666-666666666612", cs301Id, groupBId, "T002", "Week 10 Lab", "Lab", 10, new DateTimeOffset(2026, 11, 28, 15, 0, 0, TimeSpan.Zero))
        );

        await db.SaveChangesAsync();
    }

    private static TeachingSession MakeSession(string id, Guid moduleId, Guid? groupId, string tutorId, string title, string type, short week, DateTimeOffset start) =>
        new() {
            SessionId = Guid.Parse(id),
            ModuleOccurrenceId = moduleId,
            TeachingGroupId = groupId,
            TutorUniversityId = tutorId,
            SessionTitle = title,
            SessionType = type,
            TeachingWeek = week,
            StartTime = start,
            EndTime = start.AddHours(1),
            IsCompleted = true
        };
}