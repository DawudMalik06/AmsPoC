using Ams.Contracts.Attendance;
using Ams.Modules.AttendanceManagement.Application.Ports;
using Ams.Modules.AttendanceManagement.Application.Queries;
using Ams.Modules.AttendanceManagement.Application.UseCases;
using Ams.Modules.AttendanceManagement.Domain;
using Ams.Modules.AttendanceManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ams.Modules.AttendanceManagement;

public static class AttendanceModuleExtensions {
    public static IServiceCollection AddAttendanceModule(this IServiceCollection services, IConfiguration configuration) {
        services.AddDbContext<AttendanceDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "attendance")));

        services.AddScoped<IAttendanceRepository, EfAttendanceRepository>();
        services.AddScoped<IOverrideAttendanceUseCase, OverrideAttendanceUseCase>();
        services.AddScoped<IAttendanceQuery, AttendanceQueries>();

        return services;
    }

    public static async Task InitialiseAttendanceModuleAsync(this IServiceProvider services) {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AttendanceDbContext>();
        await db.Database.MigrateAsync();

        if (await db.AttendanceRecords.AnyAsync()) {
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

        //cross-module GUIDs (avoids querying auth/academic schemas directly in seeding)
        var cs301Id = Guid.Parse("22222222-2222-2222-2222-222222222201");
        var drStonesId = Guid.Parse("11111111-1111-1111-1111-111111111101");
        var johnId = Guid.Parse("44444444-4444-4444-4444-444444444401");
        var aliceId = Guid.Parse("44444444-4444-4444-4444-444444444402");
        var samId = Guid.Parse("44444444-4444-4444-4444-444444444403");

        //completed sessions (10 sessions, 2 in week 10 (wireframe match) -> wk2 start)
        Guid[] sessions = [
            Guid.Parse("66666666-6666-6666-6666-666666666602"), //wk 2
            Guid.Parse("66666666-6666-6666-6666-666666666603"), //wk 3
            Guid.Parse("66666666-6666-6666-6666-666666666604"), //wk 4
            Guid.Parse("66666666-6666-6666-6666-666666666605"), //wk 5
            Guid.Parse("66666666-6666-6666-6666-666666666606"), //wk 6
            Guid.Parse("66666666-6666-6666-6666-666666666607"), //wk 7
            Guid.Parse("66666666-6666-6666-6666-666666666608"), //wk 8
            Guid.Parse("66666666-6666-6666-6666-666666666609"), //wk 9 Lab (Group A)
            Guid.Parse("66666666-6666-6666-6666-666666666610"), //wk 10
            Guid.Parse("66666666-6666-6666-6666-666666666611")  //wk 10 Lab (Group A)
        ];

        AttendanceStatus[] johnStatuses = [
            AttendanceStatus.Present, AttendanceStatus.Present, AttendanceStatus.Present, AttendanceStatus.Present,
            AttendanceStatus.Present, AttendanceStatus.Present, AttendanceStatus.Present, AttendanceStatus.Present,
            AttendanceStatus.Present, AttendanceStatus.Absent
        ];

        AttendanceStatus[] aliceStatuses = [
            AttendanceStatus.Present, AttendanceStatus.Absent, AttendanceStatus.AuthorisedAbsence, AttendanceStatus.Absent,
            AttendanceStatus.LeftEarly, AttendanceStatus.Absent, AttendanceStatus.AuthorisedAbsence, AttendanceStatus.Present,
            AttendanceStatus.Present, AttendanceStatus.Present
        ];

        AttendanceStatus[] samStatuses = [
            AttendanceStatus.Present, AttendanceStatus.Absent, AttendanceStatus.Absent, AttendanceStatus.LeftEarly,
            AttendanceStatus.AuthorisedAbsence, AttendanceStatus.Absent, AttendanceStatus.AuthorisedAbsence, AttendanceStatus.Absent,
            AttendanceStatus.Present, AttendanceStatus.LateArrival
        ];

        var seededAt = new DateTimeOffset(2026, 11, 28, 14, 0, 0, TimeSpan.Zero);
        var records = new List<AttendanceRecord>();

        for (var i = 0; i < sessions.Length; i++) {
            var idx = (i + 1).ToString("D2");
            records.Add(new AttendanceRecord(Guid.Parse($"77777777-7777-7777-7777-7777777701{idx}"), sessions[i], johnId, cs301Id, johnStatuses[i], seededAt));
            records.Add(new AttendanceRecord(Guid.Parse($"77777777-7777-7777-7777-7777777702{idx}"), sessions[i], aliceId, cs301Id, aliceStatuses[i], seededAt));
            records.Add(new AttendanceRecord(Guid.Parse($"77777777-7777-7777-7777-7777777703{idx}"), sessions[i], samId, cs301Id, samStatuses[i], seededAt));
        }

        db.AttendanceRecords.AddRange(records);

        //audit entry so override history can be inspected immediately
        var aliceWk9RecordId = Guid.Parse("77777777-7777-7777-7777-777777770208");

        db.AttendanceAuditLogs.AddRange(
            new AttendanceAuditLog {
                AuditLogId = Guid.Parse("88888888-8888-8888-8888-888888888801"),
                AttendanceRecordId = aliceWk9RecordId,
                PreviousStatus = AttendanceStatus.Absent,
                NewStatus = AttendanceStatus.LateArrival,
                ReasonCategory = OverrideReasonCategory.RegistrationError,
                ReasonExplanation = null,
                ChangedByUserId = drStonesId,
                ChangedByName = "Dr J. Stones",
                ChangedAt = new DateTimeOffset(2026, 11, 21, 14, 15, 0, TimeSpan.Zero)
            },
            new AttendanceAuditLog {
                AuditLogId = Guid.Parse("88888888-8888-8888-8888-888888888802"),
                AttendanceRecordId = aliceWk9RecordId,
                PreviousStatus = AttendanceStatus.LateArrival,
                NewStatus = AttendanceStatus.Present,
                ReasonCategory = OverrideReasonCategory.Other,
                ReasonExplanation = "Student confirmed on time, card tap delayed",
                ChangedByUserId = drStonesId,
                ChangedByName = "Dr J. Stones",
                ChangedAt = new DateTimeOffset(2026, 11, 21, 14, 40, 0, TimeSpan.Zero)
            }
        );

        await db.SaveChangesAsync();
    }
}