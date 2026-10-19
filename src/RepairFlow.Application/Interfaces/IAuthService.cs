using RepairFlow.Application.DTOs.Auth;

namespace RepairFlow.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto dto, CancellationToken ct);
        Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterStaffAsync(RegisterStaffDto dto);
    }
}
