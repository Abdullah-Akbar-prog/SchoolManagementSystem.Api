using MediatR;
using SchoolManagementSystem.Application.Common.Responses;
using SchoolManagementSystem.Application.DTO_s;

namespace SchoolManagementSystem.Application.Account.Commands.RefreshToken
{
    public class RefreshTokenCommand : IRequest<ResponseDto<TokenResponseDto>>
    {
        public RefreshTokenRequestDto RefreshTokenRequestDto { get; set; }
    }
}
