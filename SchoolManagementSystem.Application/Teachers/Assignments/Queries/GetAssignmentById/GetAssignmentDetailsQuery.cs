using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s.Assignment.Teacher;

namespace SchoolManagementSystem.Application.Teachers.Assignments.Queries.GetAssignmentById
{
    public class GetAssignmentDetailsQuery : IRequest<ResponseDto<AssignmentDetailsDto>>
    {
        public int AssignmentId { set; get; }
        public string TeacherId { set; get; }
    }
}
