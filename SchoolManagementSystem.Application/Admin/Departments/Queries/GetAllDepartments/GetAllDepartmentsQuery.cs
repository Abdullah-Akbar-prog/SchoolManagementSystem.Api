using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s.Department;

namespace SchoolManagementSystem.Application.Admin.Departments.Queries.GetAllDepartments
{
    public class GetAllDepartmentsQuery : IRequest<ResponseDto<List<DepartmentDto>>>
    {

    }
}