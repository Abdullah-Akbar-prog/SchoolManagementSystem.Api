using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s.Course;

namespace SchoolManagementSystem.Application.Admin.Courses.Commands.CreateCourse
{
    public class CreateCourseCommand : IRequest<ResponseDto<bool>>
    {
        public CreateCourseDto CourseDto { get; set; }
        public string AdminId { get; set; }
    }
}
