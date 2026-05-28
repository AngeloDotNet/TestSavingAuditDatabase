namespace TestSavingAuditDatabase.Entities.Interfaces;

public interface ISoftDeletable
{
	//bool IsDeleted { get; set; }
	//DateTime? DeletedOnUtc { get; set; }
	//string DeletedUser { get; set; }
	bool IsDeleted { get; set; }
	DateTime? DeletedAt { get; set; }
	string? DeletedBy { get; set; }
}