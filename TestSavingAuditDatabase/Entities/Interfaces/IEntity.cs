namespace TestSavingAuditDatabase.Entities.Interfaces;

public interface IEntity<TKey> : IAuditable
{
	TKey Id { get; set; }
}