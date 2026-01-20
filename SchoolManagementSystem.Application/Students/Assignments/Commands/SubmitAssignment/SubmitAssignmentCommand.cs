using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s.Assignment.Student;

namespace SchoolManagementSystem.Application.Students.Assignments.Commands.SubmitAssignment
{
    public class SubmitAssignmentCommand : IRequest<ResponseDto<bool>>
    {
        public SubmitAssignmentDto SubmitAssignmentDto { get; set; }
        public string StudentId { get; set; }
    }
}