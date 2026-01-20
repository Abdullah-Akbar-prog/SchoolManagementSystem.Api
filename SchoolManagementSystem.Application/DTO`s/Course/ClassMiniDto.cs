using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.DTO_s.Course
{
    public class ClassMiniDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Semester Semester { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
