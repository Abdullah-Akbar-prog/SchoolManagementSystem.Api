using Microsoft.AspNetCore.Http;

namespace SchoolManagementSystem.Application.DTO_s.Assignment.Student
{
    public class SubmitAssignmentDto
    {
        public int AssignmentId { get; set; }
        public IFormFile File { get; set; }
    }
}
