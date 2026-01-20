using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.DTO_s.Class
{
    public class CreateClassDto
    {
        public string Name { get; set; }
        public bool IsActive { set; get; } = true;
        public Semester Semester { set; get; }
        public DateOnly StartDate { set; get; }
        public DateOnly EndDate { set; get; }
        public int CourseId { set; get; }
    }
}
