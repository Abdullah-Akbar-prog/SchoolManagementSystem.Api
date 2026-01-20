using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s.Attendance.Teacher;

namespace SchoolManagementSystem.Application.Teachers.Attendances.Queries.GetAttendanceHistory
{
    public class GetAttendanceHistoryCommand : IRequest<ResponseDto<List<AttendanceHistoryDto>>>
    {
        public int ClassId { set; get; }
        public string TeacherId { get; set; }
    }
}