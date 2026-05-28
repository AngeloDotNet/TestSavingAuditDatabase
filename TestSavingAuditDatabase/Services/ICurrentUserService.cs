namespace TestSavingAuditDatabase.Services;

public interface ICurrentUserService
{
	string? UserName { get; }
}