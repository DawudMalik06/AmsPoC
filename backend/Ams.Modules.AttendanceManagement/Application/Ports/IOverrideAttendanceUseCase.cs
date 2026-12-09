using Ams.Contracts.Attendance;
using Ams.Modules.AttendanceManagement.Application.Dtos;

namespace Ams.Modules.AttendanceManagement.Application.Ports;

public interface IOverrideAttendanceUseCase {
    Task<AttendanceRecordDto> ExecuteAsync(OverrideCommand command);
}