using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s.Course;

namespace SchoolManagementSystem.Application.Admin.Courses.Queries.GetAllCourses
{
    public class GetAllCoursesQuery : IRequest<ResponseDto<List<CourseDto>>>
    {
    }
}
