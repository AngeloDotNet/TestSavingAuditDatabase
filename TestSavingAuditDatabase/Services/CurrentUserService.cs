namespace TestSavingAuditDatabase.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
	public string? UserName => httpContextAccessor.HttpContext?.User?.Identity?.Name;
}