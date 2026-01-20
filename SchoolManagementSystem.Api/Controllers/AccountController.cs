using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Account.Commands.Login;
using SchoolManagementSystem.Application.Account.Commands.RefreshToken;
using SchoolManagementSystem.Application.Account.Commands.Register;
using SchoolManagementSystem.Application.DTO_s;

namespace SchoolManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IMediator mediator;

        public AccountController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var result = await mediator.Send(new RegisterCommand
            {
                RegisterDto = registerDto
            });
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var result = await mediator.Send(new LoginCommand
            {
                LoginDto = loginDto
            });
            return Ok(result);
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto refreshTokenRequestDto)
        {
            var result = await mediator.Send(new RefreshTokenCommand
            {
                RefreshTokenRequestDto = refreshTokenRequestDto
            });
            return Ok(result);
        }
    }
}
