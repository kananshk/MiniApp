namespace MiniApp.Domain.Entities;

public sealed class Category
{
	public int Id { get; init; }
	public string Name { get; set; } = string.Empty;
	public DateTime CreatedDate { get; init; }
}
