namespace SchoolManagementSystem.Application.DTO_s.Course
{
    public class UpdateCourseDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int? Credits { get; set; }
        public int? DepartmentId { get; set; }
    }
}
