using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s.Assignment.Teacher;

namespace SchoolManagementSystem.Application.Teachers.Assignments.Queries.GetTeacherAssignments
{
    public class GetTeacherAssignmentsQuery : IRequest<ResponseDto<List<GetTeacherAssignmentDto>>>
    {
        public string TeacherId { get; set; }
    }
}