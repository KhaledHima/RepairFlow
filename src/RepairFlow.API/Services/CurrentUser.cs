using RepairFlow.Application.Interfaces;
using System.Security.Claims;

namespace RepairFlow.API.Services
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _accessor;
        public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

        private ClaimsPrincipal Principal => _accessor.HttpContext?.User
            ?? throw new InvalidOperationException("No active HTTP context.");

        public int UserId => int.Parse(Principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
        public bool IsInRole(string role) => Principal.IsInRole(role);
    }
}
