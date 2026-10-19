using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairFlow.Application.DTOs.Auth;
using RepairFlow.Application.Interfaces;

namespace RepairFlow.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public readonly IAuthService _auth;
        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto, CancellationToken ct)
        {
            var result = await _auth.LoginAsync(dto, ct);
            return result is null ? Unauthorized(new { message = "Invalid credentials." }) : Ok(result);
        }

        [HttpPost("register-staff")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegisterStaff(RegisterStaffDto dto)
        {
            var (ok, errors) = await _auth.RegisterStaffAsync(dto);
            return ok ? StatusCode(StatusCodes.Status201Created) : BadRequest(new { errors });
        }
    }
}
