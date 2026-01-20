using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.DTO_s.Attendance.Teacher
{
    public class AttendanceHistoryDto
    {
        public string StudentId { set; get; }
        public string StudentName { set; get; }
        public string MarkedByTeacherId { get; set; }
        public AttendanceStatus Status { set; get; }
        public DateOnly Date { set; get; }
    }
}
