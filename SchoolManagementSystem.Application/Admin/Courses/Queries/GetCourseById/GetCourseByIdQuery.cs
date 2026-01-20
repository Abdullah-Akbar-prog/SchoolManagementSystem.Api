using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s.Course;

namespace SchoolManagementSystem.Application.Admin.Courses.Queries.GetCourseById
{
    public class GetCourseByIdQuery : IRequest<ResponseDto<CourseDto>>
    {
        public int Id { get; set; }
    }
}
