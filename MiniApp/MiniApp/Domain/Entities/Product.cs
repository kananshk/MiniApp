namespace MiniApp.Domain.Entities;

public sealed class Product
{
	public int Id { get; init; }
	public string Name { get; set; } = string.Empty;
	public int Count { get; set; }
	public decimal Price { get; set; }
	public Category Category { get; set; } = null!;
	public DateTime CreatedDate { get; init; }
}
