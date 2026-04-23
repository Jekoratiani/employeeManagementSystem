using System.Security.Claims;

namespace Management.services
{
    public class CurentEmployeeService(IHttpContextAccessor httpContextAccessor) : ICurentEmployeeService
    {
        public Guid EmployeeId =>
            Guid.Parse(
                httpContextAccessor.HttpContext?.User
                    .FindFirstValue("EmployeeId")
                ?? throw new UnauthorizedAccessException("UserId claim missing")
            );

        public List<string> EmployeePositions =>
            httpContextAccessor.HttpContext?.User
                .Claims
                .Where(item => item.Type == "Position")
                .Select(item => item.Value)
                .ToList()
                ?? throw new UnauthorizedAccessException("Position claim missing");
    }
}
