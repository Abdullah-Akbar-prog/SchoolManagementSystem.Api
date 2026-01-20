using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s;

namespace SchoolManagementSystem.Application.Account.Commands.Login
{
    public class LoginCommand : IRequest<ResponseDto<LoginResponseDto>>
    {
        public LoginDto LoginDto { get; set; }
    }
}
