namespace TestSavingAuditDatabase.Entities.Interfaces;

public interface IAuditable : ISoftDeletable
{
	//DateTime CreatedOnUtc { get; set; }
	//string CreatedUser { get; set; }

	//DateTime UpdatedOnUtc { get; set; }
	//string UpdatedUser { get; set; }

	DateTime CreatedAt { get; set; }
	string? CreatedBy { get; set; }

	DateTime? UpdatedAt { get; set; }
	string? UpdatedBy { get; set; }
}