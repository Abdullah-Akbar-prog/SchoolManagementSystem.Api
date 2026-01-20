namespace SchoolManagementSystem.Application.DTO_s.Course
{
    public class CreateCourseDto
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public int Credits { get; set; }
        public int DepartmentId { get; set; }
    }
}
